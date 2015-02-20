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
        private Specification<T> specification = default(Specification<T>) ; 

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
            specification = new Specification<T>(expression);
        }

        /// <summary>
        /// Adds an and expression to the specification being built
        /// </summary>
        /// <param name="expression">Expression to add to expression</param>
        public void AddAnd(Expression<Func<T, bool>> expression)
        {
            specification = specification == null ? new Specification<T>(expression) : specification.And(expression);
        }

        /// <summary>
        /// Adds an or expresssion to the specification being built
        /// </summary>
        /// <param name="expression"></param>
        public void AddOr(Expression<Func<T, bool>> expression)
        {
            specification = specification==null? new Specification<T>(expression) : specification.Or(expression);
        }
        
        /// <summary>
        /// Returns specification
        /// </summary>
        /// <returns>Constructed specification</returns>
        /// <exception cref="NoSpecificationConstraintsProvidedException">Thrown if no expressions have been provided</exception>
        public Specification<T> ToSpecification()
        {
            if (specification == default(Specification<T>))
            {
                throw new NoSpecificationConstraintsProvidedException();
            }
            return specification;            
        }

    }
}
