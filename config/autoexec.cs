//== Clear out the lastMission so that mod-specific config files can set it
$pref::lastMission = "";
//== Since it is critical that mission voting be allowed for the Mod Carousel to function, reapply every "allow mission voting" mod variable we know of
$Server::PAMission = TRUE;
$Server::PVMission = TRUE;
$Server::VotingEnabled = TRUE;

$Anarchy:PAMission = TRUE;
$Anarchy:PVMission = TRUE;
$Apocalypse::PublicChngMission = TRUE;
$HaVoC::PAMission = TRUE;
$HaVoC::PVMission = TRUE;
$Insomniax::PAMission = TRUE;
$Insomniax::PVMission = TRUE;
$mega::PAMission = TRUE; //== Ultra Renegades ZX
$Meltdown::ChangeMissionVote = TRUE;
$novote = FALSE; //== SEX and variants
$Paintball::PAMission = TRUE;
$Paintball::PVMission = TRUE;
$Reneg::PAMission = TRUE;
$Reneg::PVMission = TRUE;
$Reneg::VoteMission = TRUE;
$ultra_renegades::PAMission = TRUE;
$ultra_renegades::PVMission = TRUE;
$USW:PAMission = TRUE;
$USW:PVMission = TRUE;
$XKmod::PAMission = TRUE;
$XKmod::PVMission = TRUE;
