#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""FLiNG 修改器资源解包器

用法:
    python fling_unpack.py <Trainer.exe> <输出目录>

原理:
    1. 用 pefile 读取 RCDATA 资源 UI / COVER / REMOTE / WAVE。
    2. UI 与 COVER 使用 32 字节循环 XOR；密钥由 UI 前 32 字节与标准 DOS 头异或得到：
         key32 = UI[0:32] XOR 4D5A90000300000004000000FFFF0000
                                B8000000000000004000000000000000
       plain[i] = cipher[i] XOR key32[i % 32]
    3. 解密后的 UI 是 .NET Framework WPF 程序集 FLiNGTrainerGUI_WPF.dll。
"""
from __future__ import annotations

import argparse
import hashlib
import json
import os
import sys

try:
    sys.stdout.reconfigure(encoding="utf-8")
    sys.stderr.reconfigure(encoding="utf-8")
except Exception:
    pass

try:
    import pefile
except ImportError:
    print("需要安装 pefile: pip install pefile", file=sys.stderr)
    raise

STD_MZ32 = bytes.fromhex(
    "4d5a90000300000004000000ffff0000"
    "b8000000000000004000000000000000"
)


def extract_resources(pe: "pefile.PE") -> dict[str, list[bytes]]:
    """按资源类型名收集 RCDATA 内容。"""
    result: dict[str, list[bytes]] = {}
    if not hasattr(pe, "DIRECTORY_ENTRY_RESOURCE"):
        return result
    for type_entry in pe.DIRECTORY_ENTRY_RESOURCE.entries:
        type_name = type_entry.name.decode("utf-8", "replace") if type_entry.name else str(type_entry.struct.Id)
        if not hasattr(type_entry, "directory"):
            continue
        for name_entry in type_entry.directory.entries:
            if not hasattr(name_entry, "directory"):
                continue
            for lang_entry in name_entry.directory.entries:
                if not hasattr(lang_entry, "data"):
                    continue
                data = pe.get_data(lang_entry.data.struct.OffsetToData, lang_entry.data.struct.Size)
                result.setdefault(type_name, []).append(data)
    return result


def xor32(data: bytes, key: bytes) -> bytes:
    return bytes(b ^ key[i % len(key)] for i, b in enumerate(data))


def derive_key(ui: bytes) -> bytes:
    if len(ui) < 32:
        raise ValueError("UI 资源小于 32 字节")
    return bytes(a ^ b for a, b in zip(ui[:32], STD_MZ32))


def image_ext(data: bytes) -> str | None:
    if data.startswith(b"\x89PNG\r\n\x1a\n"):
        return "png"
    if data.startswith(b"\xff\xd8\xff"):
        return "jpg"
    if data.startswith(b"GIF87a") or data.startswith(b"GIF89a"):
        return "gif"
    if data.startswith(b"BM"):
        return "bmp"
    return None


def sha256(data: bytes) -> str:
    return hashlib.sha256(data).hexdigest()


def unpack(exe: str, outdir: str) -> dict:
    pe = pefile.PE(exe)
    pe.parse_data_directories()
    res = extract_resources(pe)
    if "UI" not in res:
        raise ValueError("未找到 UI 资源；可能不是 FLiNG 修改器或资源名不同")

    os.makedirs(outdir, exist_ok=True)
    manifest = {"source": os.path.abspath(exe), "source_sha256": sha256(open(exe, "rb").read()), "resources": {}}

    # UI：尝试每个语言条目，选出解密后是 PE 的那个
    ui_plain = None
    ui_key = None
    ui_raw = None
    for candidate in res["UI"]:
        key = derive_key(candidate)
        plain = xor32(candidate, key)
        if plain.startswith(b"MZ"):
            ui_plain, ui_key, ui_raw = plain, key, candidate
            break
    if ui_plain is None:
        raise ValueError("UI 资源 XOR 解密后不是 PE（密钥推导失败）")

    ui_path = os.path.join(outdir, "FLiNGTrainerGUI_WPF.dll")
    open(ui_path, "wb").write(ui_plain)
    manifest["ui"] = {
        "path": ui_path,
        "size": len(ui_plain),
        "sha256": sha256(ui_plain),
        "key32": ui_key.hex(),
        "resource_size": len(ui_raw),
    }

    # COVER：同一密钥
    covers = res.get("COVER") or []
    if covers:
        cover_plain = xor32(covers[0], ui_key)
        ext = image_ext(cover_plain) or "bin"
        cover_path = os.path.join(outdir, "COVER." + ext)
        open(cover_path, "wb").write(cover_plain)
        manifest["cover"] = {"path": cover_path, "size": len(cover_plain), "sha256": sha256(cover_plain)}

    # REMOTE / WAVE / 其他资源：原样导出
    for name in ("REMOTE", "WAVE"):
        for idx, data in enumerate(res.get(name, [])):
            if name == "REMOTE" and not data.startswith(b"MZ"):
                continue
            suffix = "dll" if name == "REMOTE" else "wav"
            fn = f"{name}_{idx}.{suffix}"
            path = os.path.join(outdir, fn)
            open(path, "wb").write(data)
            manifest["resources"].setdefault(name, []).append({"path": path, "size": len(data), "sha256": sha256(data)})

    manifest_path = os.path.join(outdir, "manifest.json")
    with open(manifest_path, "w", encoding="utf-8") as f:
        json.dump(manifest, f, ensure_ascii=False, indent=2)
    return manifest


def main() -> int:
    parser = argparse.ArgumentParser(description="解包 FLiNG 修改器内嵌的 WPF UI / 封面资源")
    parser.add_argument("exe", help="Trainer.exe 路径")
    parser.add_argument("outdir", help="输出目录")
    args = parser.parse_args()
    try:
        m = unpack(args.exe, args.outdir)
    except Exception as exc:
        print(f"失败: {exc}", file=sys.stderr)
        return 1
    print("完成:")
    print("  UI:", m["ui"]["path"], f'{m["ui"]["size"]} bytes', "SHA256", m["ui"]["sha256"])
    print("  key32:", m["ui"]["key32"])
    if "cover" in m:
        print("  COVER:", m["cover"]["path"], f'{m["cover"]["size"]} bytes')
    return 0


if __name__ == "__main__":
    raise SystemExit(main())