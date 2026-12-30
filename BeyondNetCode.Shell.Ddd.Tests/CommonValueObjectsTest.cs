using BeyondNetCode.Shell.Ddd.ValueObjects.Common;

namespace BeyondNetCode.Shell.Ddd.Test
{
    [TestClass]
    public class CommonValueObjectsTest
    {
        [TestMethod]
        [DataRow("ana@example.com", true)]
        [DataRow("  ana@example.com ", true)]
        [DataRow("ana@example", false)]
        [DataRow("a b@example.com", false)]
        [DataRow("a@@example.com", false)]
        [DataRow("", false)]
        [DataRow(null, false)]
        public void Email_Checks_The_Shape_Of_The_Trimmed_Value(string? value, bool valid)
        {
            var email = EmailValueObject.Create(value);

            email.IsValid.ShouldBe(valid);
            email.Problems.ShouldBe(valid ? [] : [EmailValueObject.DefaultInvalidCode]);
        }

        [TestMethod]
        public void Email_Longer_Than_The_Maximum_Is_Invalid()
        {
            var domain = "@example.com";

            EmailValueObject.Create(new string('a', EmailValueObject.MaxLength - domain.Length) + domain).IsValid.ShouldBeTrue();
            EmailValueObject.Create(new string('a', EmailValueObject.MaxLength - domain.Length + 1) + domain).IsValid.ShouldBeFalse();
        }

        [TestMethod]
        [DataRow("PE", true)]
        [DataRow(" PE ", true)]
        [DataRow("pe", false)]
        [DataRow("PER", false)]
        [DataRow("P1", false)]
        [DataRow("ÑA", false)]
        public void Country_Is_Two_Upper_Case_Letters(string value, bool valid) =>
            CountryCodeValueObject.Create(value).IsValid.ShouldBe(valid);

        [TestMethod]
        [DataRow("PEN", true)]
        [DataRow("pen", false)]
        [DataRow("PE", false)]
        public void Currency_Is_Three_Upper_Case_Letters(string value, bool valid) =>
            CurrencyCodeValueObject.Create(value).IsValid.ShouldBe(valid);

        [TestMethod]
        public void Actor_Is_Required_And_Has_A_Maximum_Length()
        {
            ActorIdValueObject.Create(null).Problems.ShouldBe([ActorIdValueObject.DefaultRequiredCode]);
            ActorIdValueObject.Create("  ").Problems.ShouldBe([ActorIdValueObject.DefaultRequiredCode]);
            ActorIdValueObject.Create(new string('a', ActorIdValueObject.MaxLength + 1)).Problems.ShouldBe([ActorIdValueObject.DefaultTooLongCode]);
            ActorIdValueObject.Create(new string('a', ActorIdValueObject.MaxLength)).Problems.ShouldBeEmpty();
        }

        [TestMethod]
        public void A_Derived_Type_Uses_Its_Own_Code()
        {
            var errors = new List<string>();

            ContactEmail.Create("no").CollectInto(errors);
            OrderId.Load(Guid.Empty).CollectInto(errors);

            errors.ShouldBe(["contact-email-invalid", "order-id-required"]);
        }

        [TestMethod]
        public void Operators_Compare_By_Value()
        {
            var id = Guid.NewGuid();

            (EmailValueObject.Load("ana@example.com") == EmailValueObject.Load("ana@example.com")).ShouldBeTrue();
            (EmailValueObject.Load("ana@example.com") != EmailValueObject.Load("luis@example.com")).ShouldBeTrue();
            (OrderId.Load(id) == OrderId.Load(id)).ShouldBeTrue();
            (OrderId.Load(id) == null).ShouldBeFalse();
        }

        [TestMethod]
        public void They_Read_As_The_Value_They_Wrap()
        {
            var id = Guid.NewGuid();
            string text = ContactEmail.Create("ana@example.com");
            Guid value = OrderId.Load(id);

            text.ShouldBe("ana@example.com");
            value.ShouldBe(id);
        }

        private sealed class ContactEmail : EmailValueObject
        {
            private ContactEmail(string value) : base(value)
            {
            }

            protected override string InvalidCode => "contact-email-invalid";

            public static new ContactEmail Create(string? value) => new(Normalize(value));
        }

        private sealed class OrderId : EntityIdValueObject
        {
            private OrderId(Guid value) : base(value)
            {
            }

            protected override string RequiredCode => "order-id-required";

            public static new OrderId Load(Guid value) => new(value);
        }
    }
}
