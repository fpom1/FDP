import os
import json
import random

from Monsters import Monster
from enemies import enemies



def save_monsters(monsters):
    data = {}

    for monster in monsters:
        data[monster.name] = {
            "AC": monster.AC,
            "HP": monster.HP,
            "ID": monster.ID
        }

    with open("monsters.json", "w") as file:
        json.dump(data, file, indent=4)

def load_monsters():
    monsters = []

    if os.path.exists("monsters.json"):
        with open("monsters.json", "r") as file:
            data = json.load(file)

        for name, stats in data.items():
            monster = Monster(name, stats["AC"], stats["HP"], stats["ID"])
            monsters.append(monster)

    return monsters

def is_json_empty(filepath):
    try:
        with open(filepath, "r") as f:
            data = json.load(f)
            return not data
    except (json.JSONDecodeError, FileNotFoundError):
        return True

def damage_monster(monster, amount):
    alive = monster.take_damage(amount)

    if not alive:
        monsters.remove(monster)

    save_monsters(monsters)

def damage_monster_byID(monster_id, amount):
    for monster in monsters:
        if monster.ID == monster_id:
            alive = monster.take_damage(amount)

            if not alive:
                monsters.remove(monster)

            save_monsters(monsters)
            return


if not os.path.exists("monsters.json") or is_json_empty("monsters.json"):

    save_monsters(enemies)
else:
    monsters = load_monsters()





