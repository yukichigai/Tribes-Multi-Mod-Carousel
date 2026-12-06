#!/bin/bash
# This makes change mod "Missions" in the config folder. We put them in the config\missions folder because they will still be loaded by the loadMission routine and won't clutter the *actual* missions folder, making it easier to sort through them if you need to add, remove, or change mods
rm -rf *.mis
rm -rf *.dsc
for dir in ../../*/
do
   dir=${dir%*/}
   modname="${dir##*/}"
   if [ "$modname" != "config" ] && [ "$modname" != "base" ]; then
      if ! [ -f "${modname}.dsc" ]; then
        cp "YYLoadNewMod.ds_" "${modname}.dsc"
        cp "YYLoadNewMod.mi_" "${modname}.mis"
      fi
   fi
done
