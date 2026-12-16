using BeyondNetCode.Shell.Ddd.Interfaces;
using BeyondNetCode.Shell.Ddd.Services.Impl;

namespace BeyondNetCode.Shell.Ddd
{

    /// <summary>
    /// Represents the base class for aggregate roots in the domain-driven design.
    /// </summary>
    /// <typeparam name="TAggregateRoot">The type of the aggregate root.</typeparam>
    /// <typeparam name="TProps">The type of the properties of the aggregate root.</typeparam>
    public abstract class AggregateRoot<TAggregateRoot, TProps> : Entity<TAggregateRoot, TProps>, IAggregateRoot 
                       where TAggregateRoot : class
                       where TProps : class, IProps
    {
        public int Version { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="AggregateRoot{TAggregateRoot, TProps}"/> class.
        /// </summary>
        /// <param name="props">The properties of the aggregate root.</param>
        protected AggregateRoot(TProps props) : base(props)
        {
            DomainEvents = new DomainEventsManager(this);
        }

        #region DomainEvents    

        /// <summary>
        /// The domain events associated with the entity.
        /// </summary>
        public DomainEventsManager DomainEvents { get; private set; }

        #endregion
    }
}