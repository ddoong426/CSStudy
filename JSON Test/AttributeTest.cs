using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JSON_Test
{
    [History("김동주", Version = 1.00, ChangeValue = "첫 애트리뷰트 사용")]
    public class AttributeTest
    {
        // Attribute : 코드에 대한 부가 정보를 저장하는 메타 데이터에 내용을 기록하고 읽을 수 있도록 하는 기능
        // 기본 적인 학습 목표 : 메타 데이터에 Attribute를 사용하여 정보를 저장하고 그것을 Reflection으로 읽어 오는 것을 학습한다.

        // 주석과 Attribute의 차이점이 무엇일까?

        // 주석 : 사람이 읽고 쓰는 정보를 입력하는 방식
        // Attribute : 사람이 작성하고 컴퓨터(컴파일러)가 읽는 정보입니다.

        // 컴퓨터가 정보를 읽어서 어디에 사용하는가?

        // 1. Obsolete Attribute : 이 Attribute가 선언된 멤버는 사용을 할 때 경고, 애러를 발생시키게 합니다.
        [Obsolete]
        public void OldMethod()
        {

        }

        public void NewMethod()
        {

        }

        // 2. Attribute를 우리가 직접 만들어 본다.

        public class History : System.Attribute
        {
            private string name;
            public string Name
            {
                get => name;
                set => name = value;
            }

            public double Version
            {
                get;
                set;
            }

            public string ChangeValue
            {
                get;
                set;
            }

            public History(string name)
            {
                this.name = name;
                Version = 1.0;
                ChangeValue = "Default Value";
            }

        }
    }
}
