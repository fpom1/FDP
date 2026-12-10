from Monsters import Monster
enemies = [
    ]
F = ("Creech_F",13,8)

C = ("Creech_C", 15, 50)
B = ("Creech_B",16,75)
A = ("Creech_A",17,250)

for i in  range(10):
    enemies.append(Monster(C[0]+str(i),C[1],C[2],int(i)))