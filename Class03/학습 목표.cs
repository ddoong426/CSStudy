using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Class03
{
    internal class 학습_목표
    {
        // 3강
        // 날짜 : 2024-02-13
        // 학습 목표 :
        // (1) 조건문, 반복문, 점프문 학습
        // (2) 문자열 처리에 대한 학습

        // 조건문 if, switch

        // if ( 논리연산자를 써서 데이터 크다, 작다, 같거나 다르다 ) -> True, False
        // True이면 { } 코드블럭 내용을 실행하라.

        public void Test()
        {
            int a = 10;
            if(a == 10)
            {
                Console.WriteLine("a는 10이 맞습니다.");
            }
            else
            {
                Console.WriteLine("a는 10이 아닙니다.");
            }
        }

        // switch : c# 상수, 문자열 조건으로 받습니다. 조건과 case 머시기 같으면 실행하라.

        public void SwitchTest()
        {
            int key;
            key = int.Parse(Console.ReadLine());

            switch (key)
            {
                case 1:
                    // 내용 실행
                    break;
                case 2:
                    break;
                case 3:
                    break;
            }

        }

        // 반복문 for, while, foreach문

        // for ( 초기화 ; 조건부 ; 연산 )

        // 코드 조각 구문의 첫 이름을 입력하고 tab을 두 번 입력하면 IDE에 등록된 자동 구문이 복사되어 코드에 나타난다.
        
        void LoopTest()
        {
            for (int i = 0; i < 10; i++) 
            {

            }

            while (true)
            {
                int a = 10;
                if (a == 10)
                    break;

            }
            // true에 해당하는 조건을 넣어서 향 후에 문제가 없게 설계하는게 좋다.

            // do while

            do 
            { 

            } 
            while (true);

            // foreach문 배열, 컬렉션, 일반화 프로그래밍
            // IEnumerable 인터페이스를 상속받은 객체에 대해서만 사용할 수 있는 구문

            int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            foreach(int i in arr)
            {

            }

        }


    }
}
