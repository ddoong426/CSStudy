using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Class07
{
    // 인터페이스의 이름을 정할 때는 첫 글자에 I를 쓰고 이름을 작성하는 규칙을 따른다.
    // 인터페이스의 특징
    // 1. 클래스와 다르게 인스턴스로 생성할 수 없습니다.
    // 인스턴스를 생성해서 클래스는 멤버 안에 있는 기능들을 가져와서 쓴다고 배웠습니다.
    // 객체 지향 프로그래밍 추상화
    // 2. 인터페이스를 상속하는 클래스가 공통적인 기능을 갖도록 강제하는 역할을 가진 기능입니다.
    // 3. 인터페이스의 목적은 상속을 받는 클래스들이 공통적으로
    // 기능을 사용할 수 있게 하기 위해서 internal protected, public으로 선언을 해줘야합니다.

    public interface IAttackable
    {
        // 프로퍼티, 댈리게잍, 이벤트
        public void Attack(string message); 
        // IAttackable 인터페이스 내부에 멤버를 접근해서
        // 사용할 수 없기 때문에, 기능을 구현할 필요가 없다.
    }

    class Marine : IAttackable
    {
        public void Attack(string message)
        {
            // message{문자} <- 
            Console.WriteLine($"Marine : {message}");
            // throw new NotImplementedException(); 
            // 예외 처리의 일종
        }
    }

    class Ghost : IAttackable
    {
        public void Attack(string message)
        {
            Console.WriteLine($"Ghost : {message}");
        }
    }

    public class UnitManager
    {
        private readonly IAttackable attack;

        public UnitManager(IAttackable attack)
        {
            this.attack = attack;
        }

        public void UnitAttackExecute()
        {
            attack.Attack("실제로 유닛이 공격하는 기능을 항 후에 만든다.");
        }
    }

    class Test
    {
        void Example()
        {

        }
    }
}
