using System.Collections.Generic;

namespace FLiNGTrainerGUI_WPF;

public class UIText
{
	public static Dictionary<UILanguage, string> GameTitle = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> VersionTitle = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_GameProcessName = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_GameProcessID = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_Credit = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_TrainerVersion = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_CheckForUpdate = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_UpdateAvailable = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_LatestVersion = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_OutdatedVersion = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_Hotkeys = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_Options = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> ErrorTitle = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> GameNotDetectedError = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_AdsBy3DM = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> OptionListError = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> CheatOptionsSaved = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_FLiNGTrainerApp = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_SupportAuthor = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_TrainerRequest = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_UpdateRequest = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_ContributeReason = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_FLiNGTrainerApp_Url = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_SupportAuthor_Url = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_TrainerRequest_Url = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_UpdateRequest_Url = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_TrainerSettings = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_CustomizableHotkeys = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_CustomizableHotkeys_Note = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_SaveTrainerValues = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_SaveTrainerValues_Note = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_AutoActivateOptions = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_AutoActivateOptions_Note = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_SaveActiveOptions = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_SaveActiveOptions_Note = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_EditHokeyOverlayTitle = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_EditHokeyOverlayMessage_1 = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Label_EditHokeyOverlayMessage_2 = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> Text_Apply = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> LaunchGamePassVersion = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> GamePassVersionFileNotExists = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> PleaseWaitForGamePassVersion = new Dictionary<UILanguage, string>();

	public static Dictionary<UILanguage, string> InstallAntiCheatBypass = new Dictionary<UILanguage, string>();

	public static UILanguage SelectedLanguage = UILanguage.NONE;

	public static void Initialize()
	{
		GameTitle[UILanguage.CHS] = "";
		GameTitle[UILanguage.CHT] = "";
		GameTitle[UILanguage.ENG] = "";
		VersionTitle[UILanguage.CHS] = "";
		VersionTitle[UILanguage.CHT] = "";
		VersionTitle[UILanguage.ENG] = "";
		OptionListError[UILanguage.CHS] = "错误：创建功能列表时发生错误。";
		OptionListError[UILanguage.CHT] = "錯誤：創建功能列表時發生錯誤。";
		OptionListError[UILanguage.ENG] = "Error: something is wrong when creating options list.";
		Label_GameProcessName[UILanguage.CHS] = "游戏进程名：";
		Label_GameProcessName[UILanguage.CHT] = "遊戲進程名：";
		Label_GameProcessName[UILanguage.ENG] = "Game Process Name:";
		Label_GameProcessID[UILanguage.CHS] = "进程ID：";
		Label_GameProcessID[UILanguage.CHT] = "進程ID：";
		Label_GameProcessID[UILanguage.ENG] = "Process ID: ";
		ErrorTitle[UILanguage.CHS] = "错误";
		ErrorTitle[UILanguage.CHT] = "錯誤";
		ErrorTitle[UILanguage.ENG] = "Error";
		Text_Apply[UILanguage.CHS] = "应用";
		Text_Apply[UILanguage.CHT] = "應用";
		Text_Apply[UILanguage.ENG] = "APPLY";
		LaunchGamePassVersion[UILanguage.CHS] = "运行 Game Pass 版本";
		LaunchGamePassVersion[UILanguage.CHT] = "運行 Game Pass 版本";
		LaunchGamePassVersion[UILanguage.ENG] = "Launch Game Pass Version";
		InstallAntiCheatBypass[UILanguage.CHS] = "安装绕过反作弊文件";
		InstallAntiCheatBypass[UILanguage.CHT] = "安裝繞過反作弊文件";
		InstallAntiCheatBypass[UILanguage.ENG] = "Install Anti-Cheat Bypass";
		GamePassVersionFileNotExists[UILanguage.CHS] = "Game Pass版本文件不存在或位置已改变\n\n请尝试以正常方式运行Game Pass版本游戏\n\n如果检测到反作弊，修改器会重新检测Game Pass版本游戏文件位置";
		GamePassVersionFileNotExists[UILanguage.CHT] = "Game Pass版本文件不存在或位置已改變\n\n請嘗試以正常方式運行Game Pass版本遊戲\n\n如果檢測到反作弊，修改器會重新檢測Game Pass版本遊戲文件位置";
		GamePassVersionFileNotExists[UILanguage.ENG] = "Game Pass version file doesn't exist or has changed location.\n\nPlease try to launch the Game Pass version from Windows.\n\nTrainer will try to find the game file location if anti-cheat is detected.";
		PleaseWaitForGamePassVersion[UILanguage.CHS] = "正在运行游戏，请稍等一会";
		PleaseWaitForGamePassVersion[UILanguage.CHT] = "正在運行遊戲，請稍等一會";
		PleaseWaitForGamePassVersion[UILanguage.ENG] = "Game is launching, this may take a while.";
		GameNotDetectedError[UILanguage.CHS] = "未检测到游戏进程，请先运行游戏再激活修改功能。";
		GameNotDetectedError[UILanguage.CHT] = "未檢測到遊戲進程，請先運行遊戲再激活修改功能。";
		GameNotDetectedError[UILanguage.ENG] = "Game is not detected, please launch the game before activating cheats.";
		Label_Credit[UILanguage.CHS] = "作者：风灵月影@3DMGAME";
		Label_Credit[UILanguage.CHT] = "作者：風靈月影@3DMGAME";
		Label_Credit[UILanguage.ENG] = "Credit: FLiNG|FLiNGTrainer.com";
		Label_TrainerVersion[UILanguage.CHS] = "修改器版本：";
		Label_TrainerVersion[UILanguage.CHT] = "修改器版本：";
		Label_TrainerVersion[UILanguage.ENG] = "Trainer Version: ";
		Label_CheckForUpdate[UILanguage.CHS] = "检查修改器版本更新";
		Label_CheckForUpdate[UILanguage.CHT] = "檢查修改器版本更新";
		Label_CheckForUpdate[UILanguage.ENG] = "Check for trainer update";
		Label_UpdateAvailable[UILanguage.CHS] = "检测到新版本修改器，点击更新";
		Label_UpdateAvailable[UILanguage.CHT] = "檢測到新版本修改器，點擊更新";
		Label_UpdateAvailable[UILanguage.ENG] = "New version found, update trainer";
		Label_LatestVersion[UILanguage.CHS] = "检测中...";
		Label_LatestVersion[UILanguage.CHT] = "檢測中...";
		Label_LatestVersion[UILanguage.ENG] = "Checking...";
		Label_OutdatedVersion[UILanguage.CHS] = "检测中...";
		Label_OutdatedVersion[UILanguage.CHT] = "檢測中...";
		Label_OutdatedVersion[UILanguage.ENG] = "Checking...";
		Label_Hotkeys[UILanguage.CHS] = "快捷键";
		Label_Hotkeys[UILanguage.CHT] = "快捷鍵";
		Label_Hotkeys[UILanguage.ENG] = "Hotkeys";
		Label_Options[UILanguage.CHS] = "功能列表";
		Label_Options[UILanguage.CHT] = "功能列表";
		Label_Options[UILanguage.ENG] = "Options";
		Label_AdsBy3DM[UILanguage.CHS] = "其他说明：Ctrl+Shift+Home禁用/启用快捷键；免费修改器，希望玩家广告支持！";
		Label_AdsBy3DM[UILanguage.CHT] = "其他說明：Ctrl+Shift+Home禁用/啟用快捷鍵；免費修改器，希望玩家廣告支持！";
		Label_AdsBy3DM[UILanguage.ENG] = "";
		Label_FLiNGTrainerApp[UILanguage.CHS] = "风灵月影修改器合集App会员版";
		Label_FLiNGTrainerApp[UILanguage.CHT] = "風靈月影修改器合集App會員版";
		Label_FLiNGTrainerApp[UILanguage.ENG] = "";
		Label_ContributeReason[UILanguage.CHS] = "如果喜欢我的修改器, 请考虑会员支持♥";
		Label_ContributeReason[UILanguage.CHT] = "如果喜歡我的修改器, 請考慮會員支持♥";
		Label_ContributeReason[UILanguage.ENG] = "Supporter Links";
		Label_SupportAuthor[UILanguage.CHS] = "支持作者";
		Label_SupportAuthor[UILanguage.CHT] = "支持作者";
		Label_SupportAuthor[UILanguage.ENG] = "Support the author";
		Label_TrainerRequest[UILanguage.CHS] = "申请制作修改器";
		Label_TrainerRequest[UILanguage.CHT] = "申請制作修改器";
		Label_TrainerRequest[UILanguage.ENG] = "Request Trainers";
		Label_UpdateRequest[UILanguage.CHS] = "申请更新修改器";
		Label_UpdateRequest[UILanguage.CHT] = "申请更新修改器";
		Label_UpdateRequest[UILanguage.ENG] = "Request Updates";
		Label_TrainerSettings[UILanguage.CHS] = "修改器设置";
		Label_TrainerSettings[UILanguage.CHT] = "修改器設置";
		Label_TrainerSettings[UILanguage.ENG] = "Trainer Settings";
		Label_CustomizableHotkeys[UILanguage.CHS] = "可编辑快捷键";
		Label_CustomizableHotkeys[UILanguage.CHT] = "可編輯快捷鍵";
		Label_CustomizableHotkeys[UILanguage.ENG] = "Edit Hotkeys";
		Label_CustomizableHotkeys_Note[UILanguage.CHS] = "(点击任意快捷键对其进行编辑) (Ctrl+Shift+Home 可禁用/启用快捷键检测)";
		Label_CustomizableHotkeys_Note[UILanguage.CHT] = "(點擊任意快捷鍵對其進行編輯) (Ctrl+Shift+Home 可禁用/啟用快捷鍵檢測)";
		Label_CustomizableHotkeys_Note[UILanguage.ENG] = "(Click on hotkeys to edit) (Ctrl+Shift+Home: disable/enable hotkeys)";
		Label_SaveTrainerValues[UILanguage.CHS] = "保存输入数值";
		Label_SaveTrainerValues[UILanguage.CHT] = "保存輸入數值";
		Label_SaveTrainerValues[UILanguage.ENG] = "Save Input Values";
		Label_SaveTrainerValues_Note[UILanguage.CHS] = "(每个功能的输入数值都将被保存，以后运行修改器无需重新输入)";
		Label_SaveTrainerValues_Note[UILanguage.CHT] = "(每個功能的輸入數值都將被保存，以後運行修改器無需重新輸入)";
		Label_SaveTrainerValues_Note[UILanguage.ENG] = "(Save all input values. Restore them on trainer start up)";
		Label_AutoActivateOptions[UILanguage.CHS] = "自动激活保存的功能";
		Label_AutoActivateOptions[UILanguage.CHT] = "自動激活保存的功能";
		Label_AutoActivateOptions[UILanguage.ENG] = "Auto Enable Options";
		Label_AutoActivateOptions_Note[UILanguage.CHS] = "(修改器检测到游戏后会自动激活被保存的功能)";
		Label_AutoActivateOptions_Note[UILanguage.CHT] = "(修改器檢測到遊戲後會自動激活被保存的功能)";
		Label_AutoActivateOptions_Note[UILanguage.ENG] = "(Enable saved options when the game is detected)";
		Label_SaveActiveOptions[UILanguage.CHS] = "保存当前激活的功能";
		Label_SaveActiveOptions[UILanguage.CHT] = "保存當前激活的功能";
		Label_SaveActiveOptions[UILanguage.ENG] = "Save Enabled Options";
		Label_SaveActiveOptions_Note[UILanguage.CHS] = "(将当前激活的功能保存，用于\"自动激活保存的功能\"选项)";
		Label_SaveActiveOptions_Note[UILanguage.CHT] = "(將當前激活的功能保存，用於\"自動激活保存的功能\"選項)";
		Label_SaveActiveOptions_Note[UILanguage.ENG] = "(Save currently enabled options for \"Auto Enable Options\")";
		CheatOptionsSaved[UILanguage.CHS] = "已成功保存当前激活的功能！";
		CheatOptionsSaved[UILanguage.CHT] = "已成功保存當前激活的功能！";
		CheatOptionsSaved[UILanguage.ENG] = "Trainer options successfully saved!";
		Label_EditHokeyOverlayTitle[UILanguage.CHS] = "请输入快捷键";
		Label_EditHokeyOverlayTitle[UILanguage.CHT] = "請輸入快捷鍵";
		Label_EditHokeyOverlayTitle[UILanguage.ENG] = "Please Enter Hotkey";
		Label_EditHokeyOverlayMessage_1[UILanguage.CHS] = "为避免编辑期间误按其他功能的快捷键，建议在游戏未运行时进行编辑";
		Label_EditHokeyOverlayMessage_1[UILanguage.CHT] = "為避免編輯期間誤按其他功能的快捷鍵，建議在遊戲運行之前進行編輯";
		Label_EditHokeyOverlayMessage_1[UILanguage.ENG] = "It's recommended to edit hotkeys when game is not running to avoid activating options by accident while editing hotkey.";
		Label_EditHokeyOverlayMessage_2[UILanguage.CHS] = "按Esc键取消编辑，如果要恢复默认快捷键，请取消\"可编辑快捷键\"选项并重启修改器";
		Label_EditHokeyOverlayMessage_2[UILanguage.CHT] = "按Esc鍵取消編輯，如果要恢復默認快捷鍵，請取消\"可編輯快捷鍵\"選項並重啟修改器";
		Label_EditHokeyOverlayMessage_2[UILanguage.ENG] = "Press Esc to cancel. To reset hotkeys, please disable the \"Edit Hotkeys\" setting and restart the trainer.";
		Label_FLiNGTrainerApp_Url[UILanguage.CHS] = "https://flingtrainer.com/cn/community/threads/4260/";
		Label_FLiNGTrainerApp_Url[UILanguage.CHT] = "https://flingtrainer.com/cn/community/threads/4260/";
		Label_FLiNGTrainerApp_Url[UILanguage.ENG] = "https://flingtrainer.com/";
		Label_SupportAuthor_Url[UILanguage.CHS] = "https://flingtrainer.com/cn/community/support_the_author";
		Label_SupportAuthor_Url[UILanguage.CHT] = "https://flingtrainer.com/cn/community/support_the_author";
		Label_SupportAuthor_Url[UILanguage.ENG] = "https://flingtrainer.com/patreon";
		Label_TrainerRequest_Url[UILanguage.CHS] = "https://flingtrainer.com/cn/community/forums/trainer-request/";
		Label_TrainerRequest_Url[UILanguage.CHT] = "https://flingtrainer.com/cn/community/forums/trainer-request/";
		Label_TrainerRequest_Url[UILanguage.ENG] = "https://flingtrainer.com/";
		Label_UpdateRequest_Url[UILanguage.CHS] = "https://flingtrainer.com/cn/community/forums/update-request/";
		Label_UpdateRequest_Url[UILanguage.CHT] = "https://flingtrainer.com/cn/community/forums/update-request/";
		Label_UpdateRequest_Url[UILanguage.ENG] = "https://flingtrainer.com/";
	}
}
