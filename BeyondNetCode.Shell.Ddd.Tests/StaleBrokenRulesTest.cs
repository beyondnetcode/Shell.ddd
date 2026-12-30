namespace BeyondNetCode.Shell.Ddd.Test
{
    /// <summary>
    /// A validation reports the rules broken now, not those of an earlier pass.
    /// </summary>
    [TestClass]
    public class StaleBrokenRulesTest
    {
        private static SampleReferenceId ValidReference() => SampleReferenceId.Create(Guid.NewGuid().ToString(), "ValidReference");

        private static SampleReferenceId InvalidReference() => SampleReferenceId.Create(Guid.NewGuid().ToString(), "SomeDefault");

        [TestMethod]
        public void Entity_Is_Valid_Again_After_Its_Validator_Rule_Is_Fixed()
        {
            var entity = SampleEntity.Create(SampleName.Create("default"), ValidReference());
            entity.IsValid().ShouldBeFalse();

            entity.SetProps(new SampleEntityProps(SampleName.Create("BeyondNet"), ValidReference()));

            entity.IsValid().ShouldBeTrue();
            entity.BrokenRules.GetBrokenRules().ShouldBeEmpty();
        }

        [TestMethod]
        public void Entity_Is_Valid_Again_After_Its_Property_Is_Fixed()
        {
            var entity = SampleEntity.Create(SampleName.Create("BeyondNet"), InvalidReference());
            entity.IsValid().ShouldBeFalse();

            entity.SetProps(new SampleEntityProps(SampleName.Create("BeyondNet"), ValidReference()));

            entity.IsValid().ShouldBeTrue();
        }

        [TestMethod]
        public void Entity_Reports_Only_The_Rules_Broken_Now()
        {
            var entity = SampleEntity.Create(SampleName.Create("default"), ValidReference());

            entity.SetProps(new SampleEntityProps(SampleName.Create("BeyondNet"), InvalidReference()));

            entity.IsValid().ShouldBeFalse();
            entity.BrokenRules.GetBrokenRules().ShouldAllBe(r => r.Property == "SampleReferenceId");
        }

        [TestMethod]
        public void Entity_Repeats_The_Same_Result_When_Nothing_Changes()
        {
            var entity = SampleEntity.Create(SampleName.Create("default"), ValidReference());

            entity.IsValid().ShouldBeFalse();
            var first = entity.BrokenRules.GetBrokenRules().Count;

            entity.IsValid().ShouldBeFalse();
            entity.BrokenRules.GetBrokenRules().Count.ShouldBe(first);
        }

        [TestMethod]
        public void Entity_Keeps_The_Rules_Added_By_Hand()
        {
            var entity = SampleEntity.Create(SampleName.Create("BeyondNet"), ValidReference());

            entity.Activate();

            entity.IsValid().ShouldBeFalse();
            entity.IsValid().ShouldBeFalse();

            entity.BrokenRules.Clear();
            entity.IsValid().ShouldBeTrue();
        }

        [TestMethod]
        public void ValueObject_Is_Valid_Again_After_Its_Value_Is_Fixed()
        {
            var value = new ShortText("too long");
            value.IsValid.ShouldBeFalse();

            value.SetValue("ok");

            value.IsValid.ShouldBeTrue();
        }

        [TestMethod]
        public void A_Validator_Does_Not_Change_The_Result_It_Already_Returned()
        {
            var value = new ShortText("too long");
            var validator = new ShortTextValidator(value);

            var first = validator.Validate(null);
            value.SetValue("ok");
            var second = validator.Validate(null);

            first.Count.ShouldBe(1);
            second.ShouldBeEmpty();
        }

        private sealed class ShortText(string value) : ValueObject<string>(value)
        {
            public override void AddValidators() => ValidatorRules.Add(new ShortTextValidator(this));

            protected override IEnumerable<object> GetEqualityComponents()
            {
                yield return GetValue();
            }
        }

        private sealed class ShortTextValidator(ValueObject<string> subject) : AbstractRuleValidator<ValueObject<string>>(subject)
        {
            public override void AddRules(RuleContext? context)
            {
                if (Subject.GetValue().Length > 5)
                {
                    AddBrokenRule("Value", "too-long");
                }
            }
        }
    }
}
