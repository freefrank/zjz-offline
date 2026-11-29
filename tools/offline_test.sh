#!/system/bin/sh
# Runs ON the device: airplane mode on -> launch -> login -> bot fight -> airplane off.
D=/sdcard/Android/data/com.dygame.fight/files
O=/sdcard/zjz_offtest
rm -rf $O; mkdir -p $O
am force-stop com.dygame.fight
cmd connectivity airplane-mode enable
sleep 4
ping -c 1 -W 2 223.5.5.5 > $O/ping.txt 2>&1
logcat -c
am start -n com.dygame.fight/.Dayu
sleep 45
screencap -p $O/1_login.png
input tap 1280 1160
sleep 20
screencap -p $O/2_main.png
echo 'OfflineServer.StartBotFight(2)' > $D/offline_cmd.lua
sleep 30
screencap -p $O/3_fight.png
logcat -d -v brief -s Unity:V > $O/unity.log
cmd connectivity airplane-mode disable
echo done > $O/done
