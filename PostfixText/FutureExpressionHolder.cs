using System;

namespace TCore.PostfixText
{
    public class FutureExpressionHolder
    {
        private readonly Func<bool> m_futureExpression;

        public FutureExpressionHolder(Func<bool> futureExpression)
        {
            m_futureExpression = futureExpression;
        }

        public bool Resolve()
        {
            return m_futureExpression();
        }
    }
}
