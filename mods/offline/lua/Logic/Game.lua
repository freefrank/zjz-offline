require "3rd/pblua/login_pb"
local eventCenter = require('eventCenter')
local lpeg = require "lpeg"

local json = require "cjson"
local util = require "3rd/cjson/util"

local battleData = require "Data/BattleData"
require "Logic/LuaClass"
require "Logic/CtrlManager"
require "Logic/FightManager"
require "Logic/UserData"
require "Logic/MainScene"
require "Common/functions"
require "Common/CurrencyFunc"
-- require "Controller/PromptCtrl"
require "Logic/Loading"
require "Logic/BattleField"
require "Common/playerPrefs"
require "Common/Notification"
require "Common/TimeUtil"
require "DYGame/Advertisement/Advertisement"        --加载广告lua脚本
local channelDef = require('DYGame.SDK.ChannelDef')
local sdkFactory = require('DYGame.SDK.SDKFactory')


--管理器--
Game = {};
local this = Game;

local game; 
local transform;
local gameObject;
local WWW = UnityEngine.WWW;

function Game.InitViewPanels()
	for i = 1, #PanelNames do
		require ("View/"..tostring(PanelNames[i]))
	end
end


--初始化完成，发送链接服务器信息--
function Game.OnInitOK()
    logWarn("Game.OnInitOK");
    AppConst.SocketPort = 2012;
    AppConst.SocketAddress = "127.0.0.1";
    networkMgr:SendConnect();

    --注册LuaView--
    this.InitViewPanels();

    CtrlManager.Init();
    FightManager.Init();
    UserData.Init();
    pcall(require, "Offline/Boot"); require "Offline/OfflineServer"; OfflineServer.Install();  -- [zjz-offline]
    Advertisement.RegisterEventFunc()

    -- local ctrl = CtrlManager.GetCtrl(CtrlNames.Prompt);
    -- if ctrl ~= nil and AppConst.ExampleMode == 1 then
    --  ctrl:Awake();
    -- end

    
    --if UnityEngine.SceneManagement.SceneManager.GetActiveScene().name ~= "BattleField" then
    --    Loading.LoadScene("BattleField")
    -- end

    logWarn('LuaFramework InitOK--->>>');

	local banhaoObj = GameObject.Find('Canvas/Image')
	if isNil(banhaoObj) then
		banhaoObj = GameObject.Find('Canvas/Image_en_')
	end
    
	if not isNil(banhaoObj) then
		-- banhaoImage = banhaoObj:GetComponent("Image")
		
	 --    local currentChannel = CustomHelper.GetChannel()
	 --    resMgr:LoadSpriteSync("sceneresource_asset", { "banhao" }, function(objs)
	 --        if not isNil(banhaoImage) and currentChannel ~= channelDef.R2_STR then 
	 --            banhaoImage.sprite = objs[0];
	 --            banhaoImage:SetNativeSize();
	 --        end
	 --    end)
	end

    -- GameObject.Find('Canvas/Image/Image'):SetActive(false)

    local LoginFacade = require "DYGame.LoginFacade.LoginUIFacade"
    local loginFacade = LoginFacade:new("LoginFacade")
    loginFacade:SendNotification("Start",nil)
end

--GooglePlay内购商品信息 0消耗品 1非消耗品 2订阅
function Game.GetGooglePlayProducts()  
    return "101,102,103,104,105,106,107,108,109,110,111,112,113,114,115,116,117,118"
end

--销毁--
function Game.OnDestroy()
	--logWarn('OnDestroy--->>>');
end