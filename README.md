# Tribes Multi-Mod Carousel

> _Carousel (n): A circular conveyor on which objects are displayed or rotated._

This is a set of scripts, configuration files, and mission files that will let you host a Starsiege: Tribes server which allows players to vote to change the mod running on the server. 

Voting is done through the "Change Mission" option in the voting menu, via a mission category named "Change Mod". This category contains Missions corresponding to the available mods on the server. When a Change Mod vote succeeds the server will reboot and reload with the new mod running.

## Requirements

The Multi-Mod Carousel will work with most versions of Starsiege: Tribes prior to 1.41. 1.41 does not currently work due to the change in the way the base game scripts are organized and executed. Support for 1.41 is possible and planned for a later date.

Servers need to be running an auto-restart program or script such as InfiniteSpawn that automatically restarts the server when the server process shuts down.

Alternate server programs such as OpenTribes are compatible with the Carousel, so long as they are capable of automatically restarting when the server process shuts down.

## Initial installation

The initial installation is simple: copy this directory (the one this Readme is in) and its subdirectories to your Tribes folder, e.g. Dynamix\Tribes. You may want to back up your existing console.cs file before installation, as this will replace it.

When you are done you should wind up with the following new (or overwritten) files in your Tribes folder:

 - console.cs
 - README.md (_you are here_)
 - base\
    - missions\
        - zzBase.dsc
        - zzBase.mis
 - config\
    - autoexec.cs
    - ModCarousel.cs
    - nextmod.cs
    - missions\
        - YYLoadNewMod.ds_
        - YYLoadNewMod.mi_
        - YYMakeModMissions.bat
        - YYMakeModMissions.sh
        - YYRemakeModMissions.bat
        - YYRemakeModMissions.sh
        
Do **not** rename, move, or delete zzBase.dsc and zzBase.mis in the base\missions\ directory. These files are needed to ensure the "Change Mod" category shows up on the first page of Mission Categories in the voting menu. (_Some mods are unable to display multiple pages of Mission Categories and will only show the first 8 categories detected._)

## Installing mods

Once the Carousel is installed you will still need to install the mods you want available on your server. 

Mods should be placed in their own folder inside the Tribes folder, e.g. you would put Shifter_v1Y's scripts.vol in Tribes\Shifter_v1Y\scripts.vol. If the mod comes in loose script files (.cs files) you can either place them in the folder direcly, or in a subfolder named "scripts", e.g. Tribes\Shifter_v1Y\scripts\\.

Due to limitations in the Tribes program itself, mod folder names cannot contain spaces or any punctuation other than hyphens (-) and underscores (_). Periods are right out. 

Do **not** place mod-specific files in any other location, even if the mod's installation instructions say so. This includes any config files that would normally be placed in Tribes\config\\. Instead place these files in the mod folder, e.g. Tribes\Shifter_v1Y\\.

Mod configuration files like ServerConfig.cs should be renamed to match the name of the folder, e.g. Tribes\Shifter_v1Y\ServerConfig.cs should be renamed Tribes\Shifter_v1Y\Shifter_v1Y.cs. Tribes will automatically execute the .cs file matching the name of the mod folder.

Mod configuration files only need to be edited for mod-specific options, e.g. disabling or enabling mod features. General server configuration for things like Server Name, Team Names, and Maximum Players can be done in ModCarousel.cs.

## Finishing steps

First, modify ModCarousel.cs to configure your server to your preferences. Most of the options are what you'd find in any ServerConfig.cs, but a few are new. Check the comments for explanations.

If you have all the mods installed that you want available on the server, run **YYMakeModMissions** in the config\missions\ folder. This will make a Change Mod mission for each mod folder you have created.

If you want your server to start with a specific mod rather than the base game, modify config\nextmod.cs. For example, if you wanted the server to start running Shifter_v1YXtreme the file would be as follows:

```
$nextMod = "Shifter_v1YXtreme";
```

Finally start the server, including ModCarousel.cs in the exec parameter. For servers using InfiniteSpawn the command would be something like this:

```
C:\Dynamix\Tribes\InfiniteSpawn.exe *Tribes +exec ModCarousel.cs -dedicated
```

## Updating the server

If you add mods to the server and want them to be available in the Change Mod list, just run **YYMakeModMissions** again. It will add new missions for the added mods.

If you removed mods and need to remove them from the Change Mod list, run **YYRemakeModMissions**. This will remove _all_ Change Mod missions before (re)creating them for every mod folder.

## Other tips and considerations

### Test mod voting functions

It's a good idea to test if you can successfully vote to switch to a Change Mod "mission" in each mod you want to run on the Carousel. Though it is rare, certain mods may have code (or a code error) that inteferes with voting to change the mission. For example, most versions of ShifterX have disabled the vote to change mission function entirely.

### Mod-specific missions

Some mods come with missions that are specifically meant to be played with that mod and _only_ that mod. If you want to make it so these missions are only available when the mod is running, you can make a "missions" folder inside the mod folder. For example, you can put the missions that come with Ultra_RenegadesVX4 in Tribes\Ultra_RenegadesVX4\missions\\. Tribes will automatically load those missions whenever Ultra_RenegadesVX4 is running, but will _not_ load them when other mods are chosen.

### Check for orphaned .dsc files (Mission Description)

On the topic of missions, almost all Tribes mods assume that if a .dsc file exists then there is a corresponding .mis mission file. Some mods also include fixed .dsc files for certain popular missions without including the .mis file itself. If a .mis file is _not_ present when a .dsc file is then this can cause the server to lock up when it tries to load the mission. Check all missions folders (base, config, or mod-specific) and make sure you do not have any orphaned .dsc files.

### Displayed mod name

Because of the changes made to console.cs, you can now easily override what is shown in the Mod Name/Server Type column for the server. All you need to do is change the value for $modList in the server configuration file. For example, if you want to change the display for the mod in the "Renegades_4" folder, just add the following line to Tribes\Renegades_4\Renegades_4.cs:

```
$modList = "Renegades 4.0b";
```

When your server is running that mod it will show "Renegades 4.0b" in the Mod Name/Server Type column.

NOTE: some mods already override the value of $modList in order to change the Mod Name/Server Type display. The above line will not work for those mods.
