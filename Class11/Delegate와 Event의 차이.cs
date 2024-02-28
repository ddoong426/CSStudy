using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Class11
{
    public delegate void MyDelegate(double money);
    internal class Delegate와_Event의_차이
    {
        // Delegate와 Event의 선언
    }

    class Bank
    {
        double balance;

        public Bank(double initMoney)
        {
            this.balance = initMoney;
        }

        public MyDelegate mydelegate;

        public double Balance => balance;

        public void DecreaseBalance(double money)
        {
            balance -= money;
            // 콜백 기능
            mydelegate.Invoke(money);
            
        }
    }

    class Player
    {
        double totalMoney;
        double currentMoney;

        public Player(double totalMoney, double bankMoney)
        {
            totalMoney = currentMoney + bankMoney;
        }

        public void DecreasePlayerMoney(double money)
        {
            totalMoney -= money;
        }
    }
}
