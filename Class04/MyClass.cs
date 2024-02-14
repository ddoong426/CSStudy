using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Class04
{
    // 1. 클래스의 기본 문법
    // 속성과 함수(메소드)

    class MyClass
    {
        // 접근 지정자 데이터 타입 이름;
        private int field_01;
        private int field_02;
        public int field_03;
        protected int field_04;
        int field_05;

        public void CallField(int value)
        {
            field_01 = value;
        }

        public int ReturnField(int value)
        {
            return field_01;
        }

        public MyClass()
        {

        }
        // 메소드 오버로딩
        public MyClass(int field_03)
        {
            this.field_03 = field_03;
        }

        #region 접근 지정자

        // 접근 지정자
        // private, public, protected
        // internal protected, internal public
        // 접근 지정자란 ?
        // 클래스 내부에 포함되어 있는 속성에 접근 범위를
        // 제한하는 지정자입니다. 

        // protected, 클래스는 다른 클래스를 상속 받을 수 있습니다.
        // base(기반) 클래스에서 속성과 기능을 받아와서 Derived(파생)
        // 클래스가 사용할 수 있게 해주는 것을 상속이라고 합니다.
        // public 쓰면 안될 것 같을 때,
        // protected 자신 클래스를 상속하는 파생 클래스에게는 접근을 허용하겠다.

        // internal
        // 같은 어셈블리 내에서 public 같은 효과를 갖고
        // 다른 어셈블리에서는 private 적용되는 접근 지정자.

        // 어셈블리 : 컴파일을 통해 만들어진 파일 C#을 부르는 말.
        // .exe - : Main메소드가 포함된 클래스는 .exe
        // .dll - : 그 이외의 다른 클래스들은 라이브러리 형태로 저장이 된다.

        // Library - Framework
        // Library : 마이크로소프트가 C#을 .NetFramework에서 구동되는
        // 프로그래밍 언어를 만들었는데, Console.WriteLine() 등
        // 프로그래머가 원할 때마다 가져다와서 쓰는 클래스 모음
        #endregion
    }

    class Test
    {
        void callMyClass()
        {
            MyClass myClass = new MyClass();
            myClass.field_03 = 3;
            Console.WriteLine(myClass.field_03);
        }
    }
}
