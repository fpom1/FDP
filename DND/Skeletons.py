import random

def Nd20(n):
    rolls = [random.randint(1, 20) for _ in range(n)]
    return max(rolls)

def SkeletonDamage(Bonus):
    return random.randint(1,6)+2+Bonus

def SingleAttack(Advantage,Bonus,AC,DamageBonus):
    damage = 0
    fails = 0
    roll = Nd20(Advantage+1)
    if roll == 20:
        damage += 2*SkeletonDamage(DamageBonus)
    elif roll == 1:
        fails += 1
    elif roll+4+Bonus >= AC:
        damage +=SkeletonDamage(DamageBonus)
    return(damage)









