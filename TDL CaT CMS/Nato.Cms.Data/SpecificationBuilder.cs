using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data
{
    /// <summary>
    /// Factory class to build a specification of type T
    /// </summary>
    /// <typeparam name="T">Specification of Type</typeparam>
    public class SpecificationBuilder<T>
    {

        /// <summary>
        /// Specification being constructed
        /// </summary>
        private Specification<T> _specification = default(Specification<T>) ;

        /// <summary>
        /// Constructor
        /// </summary>
        public SpecificationBuilder()
        {
            
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="expression">First expression for builder</param>
        public SpecificationBuilder(Expression<Func<T, bool>> expression)
        {
            _specification = new Specification<T>(expression);
        }

        /// <summary>
        /// Adds an and expression to the specification being built
        /// </summary>
        /// <param name="expression">Expression to add to expression</param>
        public void AddAnd(Expression<Func<T, bool>> expression)
        {
            _specification = _specification == null ? new Specification<T>(expression) : _specification.And(expression);
        }

        /// <summary>
        /// Ands the supplied specification with the one being built
        /// </summary>
        /// <param name="specification"></param>
        public void AddAnd(Specification<T> specification)
        {
            _specification = _specification == null
                ? new Specification<T>(specification.Predicate)
                : _specification.And(specification);
        }
 
        /// <summary>
        /// Adds an or expression to the specification being built
        /// </summary>
        /// <param name="expression"></param>
        public void AddOr(Expression<Func<T, bool>> expression)
        {
            _specification = _specification==null? new Specification<T>(expression) : _specification.Or(expression);
        }

        /// <summary>
        /// Ors the supplied specification with the one being built
        /// </summary>
        /// <param name="specification"></param>
        public void AddOr(Specification<T> specification)
        {
            _specification = _specification == null
                ? new Specification<T>(specification.Predicate)
                : _specification.Or(specification);
        }
        
        /// <summary>
        /// Returns specification
        /// </summary>
        /// <returns>Constructed specification</returns>
        /// <exception cref="NoSpecificationConstraintsProvidedException">Thrown if no expressions have been provided</exception>
        public Specification<T> ToSpecification()
        {
            return _specification;            
        }

    }
}
