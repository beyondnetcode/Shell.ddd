using BeyondNetCode.Shell.Ddd.Extensions;
using BeyondNetCode.Shell.Ddd.Services.Impl;
using MediatR;
using Moq;

namespace BeyondNetCode.Shell.Ddd.Test.Services
{
    /// <summary>
    /// Behaviour fixed in 1.1.0: optional Apply, SetId that stores the id, dispatch of an
    /// aggregate's uncommitted changes and audit timestamps with the real time.
    /// </summary>
    [TestClass]
    public class ParityFixesTest
    {
        private sealed class Aggregate : IAggregateRoot
        {
            public Aggregate() => DomainEvents = new DomainEventsManager(this);
            public int Version { get; set; }
            public IdValueObject Id { get; } = IdValueObject.Create();
            public DomainEventsManager DomainEvents { get; }
        }

        private sealed class EventWithoutApply : IDomainEvent, INotification
        {
            public IMetadata Metadata { get; private set; } = null!;
            public void SetMetadata(IMetadata metadata) => Metadata = metadata;
        }

        [TestMethod]
        public void RaiseEvent_without_an_Apply_method_records_the_event()
        {
            var aggregate = new Aggregate();

            aggregate.DomainEvents.RaiseEvent(new EventWithoutApply());

            aggregate.DomainEvents.GetUncommittedChanges().Count.ShouldBe(1);
        }

        [TestMethod]
        public void SetId_stores_the_loaded_id_on_the_entity()
        {
            var entity = SampleEntity.Create(SampleName.Create("name"), SampleReferenceId.Create(Guid.NewGuid().ToString(), "reference"));
            var id = Guid.NewGuid().ToString();

            var returned = entity.SetId(id);

            entity.Id.ShouldBeSameAs(returned);
            entity.Id.GetValue().ToString().ShouldBe(id);
        }

        [TestMethod]
        public async Task DispatchDomainEventsAsync_publishes_uncommitted_changes_and_commits_them()
        {
            var aggregate = new Aggregate();
            var domainEvent = new EventWithoutApply();
            aggregate.DomainEvents.RaiseEvent(domainEvent);
            var mediator = new Mock<IMediator>();

            await mediator.Object.DispatchDomainEventsAsync(aggregate);

            mediator.Verify(m => m.Publish(It.Is<IDomainEvent>(e => ReferenceEquals(e, domainEvent)), It.IsAny<CancellationToken>()), Times.Once);
            aggregate.DomainEvents.GetUncommittedChanges().ShouldBeEmpty();
        }

        [TestMethod]
        public void Audit_records_the_current_time_not_midnight()
        {
            var before = DateTime.UtcNow.AddSeconds(-1);

            var audit = AuditValueObject.Create("someone").GetValue();

            audit.CreatedAt.ShouldBeGreaterThanOrEqualTo(before);
            audit.CreatedAt.ShouldBeLessThanOrEqualTo(DateTime.UtcNow.AddSeconds(1));
        }

        [TestMethod]
        public void Misspelled_aliases_still_work()
        {
#pragma warning disable CS0618 // the obsolete aliases are what this test checks
            var args = new NotifyPropertyChangedContextArgs("old", "new");
            args.PreviusValue.ShouldBe(args.PreviousValue);
#pragma warning restore CS0618
        }
    }
}
