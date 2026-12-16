using Rpg.entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rpg.entity
{
    internal class Character
    {
        private string name;
        private int age;

        private string clas;

        public Character(string name, int age, string clas)
        {
            this.name = name;
            this.age = age;
            this.clas = clas;
        }

        public string getName()
        {
            return name;
        }

        public void setName(string name)
        {
            this.name = name;
        }


        public int getAge() => age;
        public void setAge(int age) this.age = age;{ 
        
        }


    
        
        public string getClas() => clas;
        public void setClas(string clas) => this.clas = clas; {

        

        }

        public virtual void Introduce()
        {

            Console.WriteLine($"Меня зовут {name}, мне {age} лет, Мой класс: {clas}. ");
        }


    }



    internal class Mage : Character
{
    private int mana;

    public Mage(string name, int age, int mana = 100)
        : base(name, age, "Маг")
    {
        this.mana = mana;
    }

    public int getMana() => mana;
    public void setMana(int mana) => this.mana = mana;

        public void CastSpell()

    {
        Console.WriteLine($"{getName()} (Маг) кастует огненный шар! Мана: {mana}");

    }
}


internal class Assasin : Character
{
    private int stealthLevel;

    public Assasin(string name, int age, int stealthLevel = 80)
        : base(name, age, "Ассасин") {
        this.stealthLevel = stealthLevel;


    }


    public int getStealthLevel() => stealthLevel;
    public void setStealthLevel(int stealthLevel) => this.stealthLevel = stealthLevel;

    public void Backstab() {

        Console.WriteLine($"{getName()} (Ассасин) наносит удар в спину! уровень скрытности: {stealthLevel}");

    }
}



internal class Warrior  : Character
{
    private int  armor;

    public Warrior(String name, int age, int armor = 50)
        : base(name, age, "Воин")
    {
        this.armor = armor;
    }

    public int getArmor() =






