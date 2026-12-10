from Main import *
from Skeletons import *
import json



DamageBonus = 3
advantage = 1
HitBonus = 0
units = 30

#damage_monster(monsters[0], 0)






for _ in range(units):
    damage_monster(monsters[0],SingleAttack(advantage,HitBonus,monsters[0].AC,DamageBonus))

#damage_monster_byID(3,SingleAttack(advantage,HitBonus,monsters[0].AC,DamageBonus))

