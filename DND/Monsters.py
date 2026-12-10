
class Monster:

    def __init__(self, name, AC, HP, ID):
        self.name = name
        self.AC = AC
        self.HP = HP
        self.ID = ID

    def take_damage(self, amount):
        self.HP -= amount

        print(f"{self.name} took {amount} damage! HP: {self.HP}")

        if self.HP <= 0:
            print(f"{self.name} has been defeated!")
            return False

        return True