#!/system/bin/sh
# ON device: airplane on -> launch -> login -> ranked bot match 10 min at 1x (with a background/resume) -> airplane off
D=/sdcard/Android/data/com.dygame.fight/files
O=/sdcard/zjz_offtest3
rm -rf $O; mkdir -p $O
am force-stop com.dygame.fight
cmd connectivity airplane-mode enable
sleep 4
logcat -c
am start -n com.dygame.fight/.Dayu
sleep 45
input tap 1280 1160
sleep 20
screencap -p $O/1_main.png
echo 'local m = OfflineServer.Ranked.ladder(); m.score = 3600; OfflineServer.Ranked.StartRanked()' > $D/offline_cmd.lua
sleep 40
screencap -p $O/2_fight.png
sleep 240
input keyevent KEYCODE_HOME
sleep 30
am start -n com.dygame.fight/.Dayu
sleep 300
screencap -p $O/3_after10min.png
echo 'local r=OfflineServer.Boot.refl() local c = OfflineServer.Bot.ctx print(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name, BattleField.curRound, OfflineServer.bootOK, c and c.built, c and c.upgraded, c and c.errors, OfflineServer.Lockstep.frame)' > $D/offline_cmd.lua
sleep 5
cp $D/offline_cmd.out $O/state.txt
logcat -d -v brief -s Unity:V > $O/unity.log
cmd connectivity airplane-mode disable
echo done > $O/done
