using System.Collections;

namespace Class04
{
    // 4강
    // 날짜 : 2024-02-14
    // 학습 목표 : 클래스의 생성 및 기본 개념 학습

    // 클래스
    // 사용자 정의 데이터 자료형이라고 부릅니다.
    // 속성과 함수(메소드)가 포함되어 있으며,
    // 클래스는 객체를 생성하고 접근하고 사용할 수 있는 집합체입니다.

    // static 한정자
    // Instance와 반대되는 개념
    // Class 자체만으로도 속성과 기능을 사용해야할 때도 있습니다.
    // 인스턴스화 하지 않고 클래스를 사용하기 위한 방법으로 제공해주는 한정자
    // EX) static void Main(){ }
    // 생성되는 Class의 순서가 보장되지 않으면 Programming 순서가
    // 보장되지 않기 때문에 static을 선언해서 Program 클래스의 인스턴스가
    // 없어도 호출하기 위해서 static으로 호출한다.

    class Test
    {
        public static int field_3;
        public int field_1;
        public int field_2;

        public Test targetTest;

        public static void ShowMessage()
        {
            Console.WriteLine("Static 한정자를 사용한 메소드.");
        }

        public void AddField()
        {
            field_3++;
        }

        public void DeepCopy(int a, int b)
        {
            Test targetTest = new Test();
            targetTest.field_1 = this.field_1;
            targetTest.field_2 = this.field_2;
        }

    }

    class Program
    {
        static void Main(string[] args)
        {
            Test test1 = new Test();
            test1.field_1 = 10;
            test1.field_2 = 20;

            Test test2 = test1;
            test2.field_2 = 30;

            // 깊은 복사

            Test test3 = new Test();
            test3.field_1 = test1.field_1;
            test3.field_2 = test2.field_2;

            Console.WriteLine($"test1의 field1의 값 : {test1.field_1}");
            Console.WriteLine($"test1의 field2의 값 : {test1.field_2}");

            Console.WriteLine($"test2의 field1의 값 : {test2.field_1}");
            Console.WriteLine($"test2의 field2의 값 : {test2.field_2}");

            // static 예시
            Test.field_3 = 10;
            test3.AddField();
            test3.AddField();
            Test.ShowMessage();

            Console.WriteLine(Test.field_3);

            // 어떨 때 static method 쓰면 좋을까?
            // MSDN class안에서 method들이 static 만들어진 것도 있고,
        }
    }
}