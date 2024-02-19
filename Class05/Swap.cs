using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Class05
{
    // 컴퓨터랑 플레이어는 랜덤으로 값을 지정을 받습니다.
    // 플레이어에게는 컴퓨터와 자신의 값을 바꿀 기회를 제공하고
    // 단, 컴퓨터의 값은 숨겨져 있습니다.
    // 운으로 플레이어가 바꿀지 말지 결정을 하여 승부가 나는 간단한 미니 게임.
    internal class Swap
    {
        // 랜덤.
        // C# 라이브러리 클래스 많이 제공해준다.

        Random rand = new Random();
        private int playerValue;
        private int computerValue;

        // 은닉화를 지키면서 playervalue, computerValue에 접근할 수 있는 코드를 작성해보세요.

        // 프로퍼티를 사용해보세요

        // public int PlayerValue
        // public int ComputerValue

        private void Initialize()
        {
            playerValue = rand.Next(1, 7); // 1 ~ 6의 값을 랜덤으로 받아올 수 있다.
            computerValue = rand.Next(1, 7);
        }

        private void SwapValue()
        {
            // player의 값과 computer의 값을 변경하는 코드를 작성.
            int temp = playerValue;
            playerValue = computerValue;
            playerValue = temp;
        }

        // SwapValue 기능을 유저가 사용할 지 말지 선택하는 기능을 한번 만들어 보세요.

        private void SelectValue()
        {
            int input;
            Console.WriteLine($"현재 플레이어의 값 : {playerValue}");
            Console.WriteLine("1. 저장 2. 교체");
            Console.Write(">> ");
            input = int.Parse(Console.ReadLine());
            Console.WriteLine(input);
            if (input == 2)
                SwapValue();
        }

        private void ShowResult()
        {
            Console.Clear();
            Console.WriteLine($"플레이어의 값 : {playerValue} 컴퓨터의 값 : {computerValue}");
            Thread.Sleep(500);
            if (playerValue > computerValue)
                Console.WriteLine("게임에서 승리하였습니다.");
            else if (playerValue < computerValue) 
                Console.WriteLine("게임에서 패배하였습니다.");
            else if (playerValue == computerValue)
                Console.WriteLine("무승부");
        }

        public void Progress()
        {
            Initialize();
            SelectValue();
            ShowResult();
        }
    }
}
