//===========================================================================//
//                          MOD LOADER "MISSION"                             //
//                                                                           //
// Instructions: rename the .dsc and .mis file to match the name of the mod  //
//  you want to your server to run once it reboots. E.g. If you want to load //
//  the mod "Shifter_v1G" then rename the file to "Shifter_v1G.mis" (and dsc)//
//  A temp file named "nextmod.cs" will be written to your config folder with//
//  the name of the mod listed as $nextMod. For example:                     //
//                                                                           //
//      $nextMod = "Shifter_v1G";                                            //
//                                                                           //
// You can also override the mod name written to the file for mods with very //
//  long names or that you otherwise that have a folder path different from  //
//  what you name the mission. Check the bottom of the mission file for an   //
//  example.                                                                 //
//                                                                           //
// You will also need to modify your console.cs to look for and load the     //
//  nextmod.cs file. Add this code just below '$Console::Prompt = "% ";' and //
//  just above 'if($dedicated)'. Your console.cs file should look like this: //
//                                                                           //
//---------------------------------------------------------------------------//
// $Console::Prompt = "% ";                                                  //
//                                                                           //
// $ConsoleWorld::DefaultSearchPath = "config;temp";                         //
// exec("nextmod.cs");                                                       //
// if($nextMod != "" && String::findSubStr($modList,$nextMod) == -1)         //
// {                                                                         //
//    $modList = $nextMod @ " " @ $modList;                                  //
//    $modCount++;                                                           //
// }                                                                         //
//                                                                           //
// if($dedicated)                                                            //
//---------------------------------------------------------------------------//
//      -- Y|yukichigai                                                      //
//===========================================================================//


$MDESC::Text = "<s3><f1>Selecting this mission will reboot the server and load the mod indicated by the mission name.";
$MDESC::Type = "Change Mod";
