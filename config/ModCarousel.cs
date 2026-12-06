//=========================================================================================================================================
// ModCarousel.cs - a version of ServerConfig.cs for use with the Multi-Mod Carousel
//=========================================================================================================================================
//$Server::Address = "LOOPBACK:28001"; // Only needed under specific network configurations
$Server::HostName = "TRIBES Multi-Mod Carousel";	// The name of your server
$Server::MaxPlayers = "24"; 				// Maximum number of players on your server
$Server::HostPublicGame = "true";			// Server will be publically listed
$pref::noIpx = "true";				// Disallow IPX/SPX binding
$Server::Port = "28001";			// Port to run server on

//== Network configuration
$pref::PacketFrame = 32;
$pref::PacketRate = 30;
$pref::PacketSize = 500;

$Server::AutoAssignTeams = "true";		// Places players on teams automatically
$Server::FloodProtectionEnabled = "true";	// Check for chat flooding players
$Server::respawnTime = "2";			// Time after death to respawn.
//== It's recommended that you configure Team Damage for each mod, as some mods should NOT have Team Damage enabled (Ultra Renegades) while others should
// $Server::TeamDamageScale = "1";			// Team Damage On/Off

$Console::LogMode = "1"; 	   			// save the console to a logfile
$Server::Password = "";			// Server Password - for passworded matches
$TelnetPort = "1234";					// Telnet port number
$TelnetPassword = "CHANGEME";				// Telnet password

//== Disable "official" server cheats (usually add all items, so on)
$ServerCheats = FALSE;
$TestCheats = FALSE;

//== Default start mission. Only set this if a specific mod has not already
if($pref::LastMission == "")
    $pref::LastMission = "Broadside";

//== CPU speed detection is broken on almost all modern systems, so fill this in with the estimated value in MHz. For Linux, "grep 'cpu MHz' /proc/cpuinfo"  will probably get you the info you want
$CPU::estimatedSpeed = "3400";

//== These variables are not used directly, but will be copied to other mod-specific variables below
$Server::emailAddress = "yourname@whatever.com";
$Server::webAddress = "www.yourwebsite.com";
$Server::ownerName = "YOURNAMEHERE";
$Server::adminName = "YOURNAMEHERE";
$ChangeModReminder = "<f1>Server mod can be changed by going to <f2>Vote<f0> > <f2>Change Mission<f0> > <f2>Change Mod<f1>.";

//============================== Server Information visible to players
$Server::Info = "A server where you can change the mod running on it!\nDon't like the mod running on the server? Vote > Change Mission > Change Mod\nAdmin: "@ $Server::adminName @" - "@ $Server::emailAddress @" -"@ $Server::webAddress;
$Server::JoinMOTD = "<jc><f1>Welcome to the Multi-Mod Carousel\nGo to Vote -> Change Mission and select from the \"Change Mod\" category to change the running mod.";

//========================================= Team Names and Default Skins
$Server::teamName0 = "Cats";				$Server::teamSkin0 = "dsword";
$Server::teamName1 = "Eagles";				$Server::teamSkin1 = "beagle";
$Server::teamName2 = "Dogs";				$Server::teamSkin2 = "swolf";
$Server::teamName3 = "Hawks";   			$Server::teamSkin3 = "cphoenix";
$Server::teamName4 = "Grape";				$Server::teamSkin4 = "purple";
$Server::teamName5 = "Lime";    			$Server::teamSkin5 = "green";
$Server::teamName6 = "Orange";				$Server::teamSkin6 = "orange";
$Server::teamName7 = "Blueberry";			$Server::teamSkin7 = "blue";

//========================================= Other match configurations
$Server::timeLimit = "30";			// Mission Time Limit In Minutes
$Server::warmupTime = "5";			// Mission Start Time (Delay before missions starts)

//========================================= Voting Variables
//== NOTE: These settings determine how easy it is for people to vote to change the running mod, so you may want to leave this alone
$Server::MinVotes = "1";        // Minimum number of players who need to vote for a vote to succeed
$Server::MinVotesPct = "0.75";  // Minimum percent of current players who need to vote for a vote to succeed
$Server::MinVoteTime = "45";
$Server::VoteFailTime = "30";			// Length Of Votes if people are NOT voting.
$Server::VoteWinMargin = "0.699999";		// Ratio of Yeh to Neh to win vote.
$Server::VotingTime = "20";			// Length Of Votes if people are voting.
//== Various other voting variables
//== NOTE: DEFINITELY do not alter these, as they are needed to ensure voting is available
$Server::PAMission = TRUE;  //== Allow Public Admins to change the mission. Sometimes also controls whether anyone can vote to change the mission
$Server::PVMission = TRUE;  //== Allow votes to change the mission
$Server::VotingEnabled = TRUE;  //== Allow voting at all
$Server::TourneyMode = FALSE;			// Disable Tournament Mode (affects voting)
//
//===== Mod-specific mandatory/security fields
//== These fields need to be filled out in various mods so that certain functions don't break. The corresponding entries in the mod-specific .cs files should be commented out entirely in case the mod re-executes its configuration file automatically
//
//== General config for various mods
$Admin::KickMessage = "You were kicked because your actions are bad and you should feel bad.";
$Server::Refresh = False; 		//== Do not refresh the server after last player drops
//
//== Admin passwords and the like
//== Admin passwords in rough order of what privileges they get, low to high. Usually activated using the "SAD(<password>);" console command
//== NOTE: Most mods normally use only one or two of these, typically Super Admin and Public Admin. Some have only one level of admin permissions, others have five. With the way I have copied these to mod-specific passwords, generally Super Admin will have all the rights needed by anyone short of the server owner (and possibly including them depending on the mod)
$PublicPassword = ""; //== Public Admins, usually community members who are considered responsible enough to be given most admin rights
$PublicAdminPassword = $PublicPassword; //== Same as the above, just named differently. Never used in mods which use the above, and vice-versa.
$RegularAdminPassword = ""; //== Rarely - but sometimes - different than just the AdminPassword. Also rarely used.
$AdminPassword = ""; //== Normal Admins. Despite being part of the base game, many mods do not use this at all. You should still set this
$SuperAdminPassword = ""; //== For most mods this is the highest rank on a server other than the actual server owner
$UltraAdminPassword = ""; //== Higher than Super Admin, very rarely used
$GodAdminPassword = ""; //== Sometimes called Master Admin. Complete and total rights to the server.
$OwnerPassword = ""; //== Password for the owner of the server. Often used in place of God Admin, but a handful of mods use them together
//
//== Anarchy
$Anarchy:PAMission = $Server::PAMission;
$Anarchy:PVMission = $Server::PVMission;
//
//== Apocalypse
// SuperAdmin Passwords:
$Apocalypse::Super[0] = $SuperAdminPassword;
$Apocalypse::Super[1] = $UltraAdminPassword;
$Apocalypse::Super[2] = $GodAdminPassword;
$Apocalypse::Super[3] = $OwnerPassword;
$Apocalypse::Super[4] = "";
$Apocalypse::Super[5] = "";
// PublicAdmin Passwords:
$Apocalypse::Public[0] = $PublicPassword;
$Apocalypse::Public[1] = $RegularAdminPassword;
$Apocalypse::Public[2] = $AdminPassword;
$Apocalypse::Public[3] = "";
$Apocalypse::Public[4] = "";
$Apocalypse::Public[5] = "";
// Voting
$Apocalypse::PublicChngMission = $Server::PVMission;
//
//== BioWasteland
//== NOTE: most options for BioWasteland are the same as Shifter, only with the "$Shifter::" prefix replaced with "$Wasteland::"
$Wasteland::PublicNotice = "<jc><f1>Help Menu: type into the chat interface <f2>#help\n" @ $ChangeModReminder;
$Wasteland::emailAddress = $Server::emailAddress;
$Wasteland::TeamKillMsg = "You have been kicked and banned for team killing. Email:" @ $Wasteland::emailAddress @ " for reinstatement.";
$Wasteland::WelcomeMsg = $Server::JoinMOTD;
$Wasteland::WelcomeDelay = "30";  //== Amount in seconds that the message is shown. If "0" message will not be displayed.
$Wasteland::RandomStart = False;		//-- Start server with a Random mission
$Wasteland::RandomMissions = False;	//-- Random Missions on/off
$Wasteland::Refresh = $Server::Refresh; 		//== Do we refresh the server after last player drops
//
//== Ecstacy
$EcstacyComment1 = $ChangeModReminder;
$Ecstacy::JoinMOTD = $Server::JoinMOTD;
//
//== Elite Renegades
$Reneg::emailAddress = $Server::emailAddress;
$ModDev = "<f2>Welcome to the Multi-Mod Carousel!";
$ModURL = $Server::webAddress;
$ModMessage = $ChangeModReminder;
//..............Server OverFlow Password............//
$Reneg::DevJoinlimit = 24;  // playercount of when to password
$Reneg::DevPassword = "";  //Password to join
$RenServer::Password = ""; // leave this alone..!!!
//
//== Genocide
$OwnerName = $Server::ownerName;
$Clan = "N/A";
$ClanTag = ":3";
$ClanSite = $Server::webAddress;
$Admin = $Server::adminName;
$Rules = $ChangeModReminder;
//
//== HaVoC
$HaVoC::PAMission = $Server::PAMission;
$HaVoC::PVMission = $Server::PVMission;
$HaVoC::SADPassword[1] = $SuperAdminPassword;
$HaVoC::SADPassword[2] = $UltraAdminPassword;
$HaVoC::MasterSADPassword[1] = $GodAdminPassword;
$HaVoC::MasterSADPassword[2] = $OwnerPassword;
$HaVoC::PAPassword[1] = $PublicPassword;
$HaVoC::PAPassword[2] = $AdminPassword;
$HaVoC::PAPassword[3] = $RegularAdminPassword;
// Taken from hvcUserList.cs
// Activated
// 	1 = Yes you are using the list.
//	0 = No you are NOT using the list.
$UserList::Activated = 0;
// Set this to the number of users in your list.
$UserList::MaxUsers = 0;
//The Actual User.
//$UserList::User[1] = "<UserNumber> <UserName> <UserPassword> <AccessLevel> <IP Masks>";
//Example of User Entries:
// $UserList::User[1] = "1 [HvC]NaTeDoGG nopassword AutoSuper 206.11.248.*";
//
//== Holocaust
$hh::PAPassword[0] = $PublicPassword;
$hh::PAPassword[1] = $RegularAdminPassword;
$hh::PAPassword[2] = $AdminPassword;
$hh::SadPassword[0] = $SuperAdminPassword;
$hh::SadPassword[1] = $UltraAdminPassword;
$hh::SadPassword[2] = $GodAdminPassword;
$hh::SadPassword[3] = $OwnerPassword;
//
//== Insomniax
$Insomniax::PAMission = $Server::PAMission;
$Insomniax::PVMission = $Server::PVMission;
//
//== Meltdown
$Meltdown::ChangeMissionVote = $Server::PVMission;
$Meltdown::JoinMOTD = $Server::JoinMOTD;
$Meltdown::KickMessage = $Admin::KickMessage;
// #######################################################
// # Server Public Admin (PA) Passwords                  #
// # Great for those clan Members who want Admin         #
// # Usage: (console) sad("Password");                   #
// # You can add up to 96 differrent PA passwords (0-95) #
// #######################################################
$Meltdown::PAPassword[0] = $PublicPassword;
$Meltdown::PAPassword[1] = $RegularAdminPassword;
$Meltdown::PAPassword[2] = $AdminPassword;
// #################################################################################
// # Server Sad Password allocation                                                #
// # Allows you to have multiple SAD passwords or store other ppl's SAD passwords. #
// # MUCH safer than Auto-Admin, but it's manual...                                #
// # You can add up to 64 differrent SAD passwords (0-63)                          #
// #################################################################################
$Meltdown::SadPassword[0] = $SuperAdminPassword;
$Meltdown::SadPassword[1] = $UltraAdminPassword;
$Meltdown::SadPassword[2] = $GodAdminPassword;
$Meltdown::SadPassword[3] = $OwnerPassword;
//
//== ModX
$AdminEnabled = false;             //Set to false to Disable ALL Admin. Period. Can be very useful eh?
// Admins
// About 'Other Info' Codes...
// These codes are for admins that you don't want to designate with an account.
// Make sure that they have these 'Codes' in thier 'Other Info' and that you have
// thier name in the Admins or SuperAdmins array.
// I recommend that you use 1's l's and I's because these appear the same on
// the standard TRIBES font.
$Admins[0] = "";
$Admins[1] = "";
$SuperAdmins[0] = "";
$SuperAdmins[1] = "";
//
//== ModX Unleashed
//Admin SAD password options
$SADEnabled = FALSE;              //Enable/Disable SAD passwords
$SADGodPassword = $GodAdminPassword;             //Sad God Password
$SADSuperPassword = $SuperAdminPassword;           //Sad Super Password
$SADAdminPassword = $PublicAdminPassword;           //Sad Pub Password
//== Y|yukichigai - enable SAD passwords if any are set
if($SADAdminPassword != "" || $SADGodPassword != "" || $SADSuperPassword != "")
    $SADEnabled = TRUE;
//
//== Nappy
$FriendPassword = ""; //== Friends of the community or owner. Lowest admin rank
$MemberPassword = ""; //== Typically for Clan members. Lower than regular admin rank
//
//== Paintball
$Paintball::PAMission = $Server::PAMission;
$Paintball::PVMission = $Server::PVMission;
//
//== PAINTBALL V. *TACTICAL_XCAL*
$ServerHost = $Server::ownerName; // Put Your Tribes Name Here, you will be the 1st person to have XList access
$ServerHost1 = ""; // Put the name of the 2nd person who you want to have XList access here
$ServerHost2 = ""; // Put the name of the 3rd person who you want to have XList access here
$AutoAdmin = "false";   // Put True Or False.  True Is On, False Is Off.
$XCaliburAdmins = ""; // Names Of XCaliburs Here
$MasterAdmins = "";   // Names Of Master Admins Here
$SuperAdmins = "";   // Names Of Super Admins Here
$PublicAdmins = "";  // Names Of Public Admins Here
$XAdminName[0] = $Server::ownerName; // PUT YOUR NAME HERE, AND DON'T DELETE IT
$XAdminName[1] = $Server::adminName;
$XAdminIP[0] = "IP:123.456.789.10";
$XCalibur::XAPassword[0] = $OwnerPassword; // PUT YOUR PASSWORD HERE AND DON'T DELETE IT
$XCalibur::XAPassword[1] = $GodAdminPassword;
//
//== Renegades
$Reneg::PAMission = $Server::PAMission;
$Reneg::PVMission = $Server::PVMission;
$Reneg::VoteMission = $Server::PVMission;
$Reneg::HostName = $Server::HostName @ "<f0> Server"; //== Some Renegades code needs the text "<f0> Server" appended to the host name for some reason
$Owner::Name = $Server::ownerName;
//
//== SEX mod
$novote = !$Server::VotingEnabled;
//
//== Shifter (various versions)
$Shifter::WelcomeMsg = $Server::JoinMOTD;
$Shifter::WelcomeDelay = "30";  //== Amount in seconds that the message is shown. If "0" message will not be displayed.
$Shifter::emailAddress = $Server::emailAddress;
$Shifter::RandomStart = False;		//-- Start server with a Random mission
$Shifter::RandomMissions = False;	//-- Random Missions on/off
$Shifter::Refresh = $Server::Refresh; 		//== Do we refresh the server after last player drops
$Server::AdminPassword = $AdminPassword;  	   // This is the password people can say VIA chat to get admin
$Server::SuperAdminPassword = $SuperAdminPassword;      // This is the password people can say VIA chat to get superadmin
$Shifter::TeamKillMsg = "You have been kicked and banned for team killing. Aim a little better next time. Email: " @ $Shifter::emailAddress @ " for reinstatement.";
$Shifter::PublicNotice = $ChangeModReminder;
//
//== Shifter 9-28-2000 and later (and some variants like v1G, GTC, 2K4/2K5)
$Shifter::TwoMinute = "True";		// -- Two Minute Warning Notice On/Off (Default = True)
$Server::Password2 = "";		// Server Password  - One that can be issued in-game -- Default: sbamatch
//==== Wild card IP's must just be left blank. Do NOT use the * in place of an octet. Note below for an example.
//==== NEW AutoAdmin - SAD Password Assignments
//==== NOTE : ALL OF THESE LINES MUST BE PRESENT FOR AUTO/SAD ADMIN TO WORK - PER PLAYER!!!
$Server::Admin["autoa", "Player"] = 0;			//== (0 or 1) 1 Turns ON AutoAdmin
$Server::Admin["noban", "Player"] = 1;			//== (0 or 1) 1 Adds player to NOBan list
$Server::Admin["ipadr", "Player"] = "IP:10.0.0";	//== Ip mask for AutoAdmining check (Left blank will NOT Autoadmin, MUST contain an IP mask to Autoadmin)
$Server::Admin["sadpw", "Player"] = "";	//== Optional SAD password for user - Left blank user will NOT be able to use SAD ability.
$Server::Admin["admin", "Player"] = 1;			//== (0 or 1) 1 Sets User to Normal Admin
$Server::Admin["super", "Player"] = 1;			//== (0 or 1) 1 Sets User to BOTH Normal/SuperAdmin
//
//== UltraGZHQ
// SuperAdmin Passwords, Up to 100 are available
$UltraGZHQ::SADPassword[1] = $SuperAdminPassword;
$UltraGZHQ::SADPassword[2] = $UltraAdminPassword;
$UltraGZHQ::SADPassword[3] = $GodAdminPassword;
$UltraGZHQ::SADPassword[4] = $OwnerPassword;
// Public Admin Passwords, Up to 100 are available
$UltraGZHQ::PAPassword[1] = $PublicPassword;
$UltraGZHQ::PAPassword[2] = $RegularAdminPassword;
$UltraGZHQ::PAPassword[3] = $AdminPassword;
//== Ultra Renegades
$Server::MOTDonTAB = true;			// Display the "Tab MOTD" when a user views the TAB menu?
$Server::TabMOTD = $ChangeModReminder;				// Message to be displayed when a user opens the tab menu.
$Admin::PublicPassword[0] = $PublicPassword;
$Admin::PublicPassword[1] = $RegularAdminPassword;
$Admin::PublicPassword[2] = $AdminPassword;
$Admin::SuperPassword[0] = $SuperAdminPassword;
$Admin::MasterPassword[0] = $UltraAdminPassword;
$Admin::MasterPassword[1] = $GodAdminPassword;
$Admin::OwnerPassword[0] = $OwnerPassword;
$ultra_renegades::PAMission = $Server::PAMission;
$ultra_renegades::PVMission = $Server::PVMission;
//
//== Ultra Renegades ZX
//== NOTE: Much like BioWasteland and Shifter, URZX config options are the same as Ultra Renegades, only with "$ultra_renegades::" replaced with "$mega::"
$mega::PAMission = $Server::PAMission;
//
//== Ultra_Tribal_Gods
$TG::KickMessage     = "Email " @ $Server::emailAddress @ " if you wish to play here again.";// Message to be displayed to the Kickee
$TG::GodPassword = $GodAdminPassword;
$TG::SADPassword[1] = $SuperAdminPassword;
$TG::SADPassword[2] = $UltraAdminPassword;
$TG::SADPassword[3] = $OwnerPassword;
$TG::PAPassword[1] = $PublicPassword;
$TG::PAPassword[2] = $RegularAdminPassword;
$TG::PAPassword[3] = $AdminPassword;
//
//== Ultra USW
$USW:PAMission = $Server::PAMission;
$USW:PVMission = $Server::PVMission;
//
//== XKmod
$XKmod::PAMission = $Server::PAMission;
$XKmod::PVMission = $Server::PVMission;
//
//=========== Master Server Listing. NOTE: This HAS been updated for the new servers
$Server::CurrentMaster = "0";
$Server::numMasters = "3";

$Server::XLMasterN0 = "IP:16.58.93.213:28000";
$Server::XLMasterN1 = "IP:51.81.187.48:28000";
$Server::XLMasterN2 = "IP:144.202.54.147:28000";

$Server::MasterAddressN0 = "t1m1.tribes1.co:28000 t1m1.tr1bes.us:28000 t1m1.pu.net:28000 t1m1.tribes0.com:28000 t1m1.kigen.co:28000 skbmaster.kigen.co:28000 t1m1.masters.tribesmasters.com:28000 t1m2.tribes1.co:28000 t1m2.pu.net:28000 t1m3.kigen.co:28000 t1m3.tribes1.co:28000 t1m3.pu.net:28000 t1m3.kigen.co:28000";
$Server::MasterAddressN1 = "t1m1.tribes1.co:28000 t1m2.tribes1.co:28000 t1m3.tribes1.co:28000";
$Server::MasterAddressN2 = "t1m1.pu.net:28000 t1m2.pu.net:28000 t1m3.pu.net:28000";
$Server::MasterName0 = "All Master Servers";
$Server::MasterName1 = "Tribes1.co";
$Server::MasterName2 = "PU.net";
