using System;
using System.Collections;

namespace Aspose.Diagram.Manipulation
{
    /// <summary>
    /// Keeps records with mathematics operators and correspond them to needed method of calculation.
    /// </summary>
    internal class OperatorsKeeper
    {
        Hashtable operators;


        #region Constructor
        public OperatorsKeeper()
        {
            operators = new Hashtable();
            Init();
        }
        #endregion Constructor

        #region Public methods
        /// <summary>
        /// Determines whether the collection contains a specific operator.
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool IsOperator(string key)
        {
            return operators.Contains(key);
        }

        /// <summary>
        /// Get max priority of operators in the array.
        /// </summary>
        /// <param name="operatorNames"></param>
        /// <returns></returns>
        public int GetMaxPriority(object[] operatorNames)
        {
            int result = 0;
            foreach (object item in operatorNames)
            {
                int priority = this.GetPriority(item.ToString());
                if (priority > result)
                    result = priority;
            }
            return result;
        }

        /// <summary>
        /// Get priority of operator.
        /// </summary>
        /// <param name="operatorName"></param>
        /// <returns></returns>
        public int GetPriority(string operatorName)
        {
            if ((operatorName == "^") || (operatorName == ">"))
                return 3;
            else if (operatorName == "*" || operatorName == "/")
                return 2;
            else if (operatorName == "+" || operatorName == "-")
                return 1;
            else
                return 0;
        }

        /// <summary>
        /// Calculate mathematic result for specified operator and 2 values.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value1"></param>
        /// <param name="value2"></param>
        /// <returns></returns>
        public double Calculate(string key, double value1, double value2)
        {
            if (operators.ContainsKey(key))
            {
                MyDelegate[] dg = (MyDelegate[])operators[key];
                try
                {
                    Object[] args = { value1, value2 };
                    return (double)dg[0].Method.Invoke(dg[0].Target, args);
                }
                catch (Exception exc)
                {
                    throw exc;
                }
            }
            return double.NaN;
        }

        #endregion Public methods

        #region Private methods

        private void Init()
        {
            this.operators.Add(FormulaConst.Operators.Multiply, new MyDelegate[]{ new MyDelegate(this,"Multiply")});
            this.operators.Add(FormulaConst.Operators.Add, new MyDelegate[]{ new MyDelegate(this,"Add")});
            this.operators.Add(FormulaConst.Operators.Divide, new MyDelegate[]{ new MyDelegate(this,"Divide")});
            this.operators.Add(FormulaConst.Operators.Subtract, new MyDelegate[]{ new MyDelegate(this,"Subtract")});
            this.operators.Add(FormulaConst.Operators.LargerThan, new MyDelegate[] { new MyDelegate(this, "LargerThan") });
            this.operators.Add(FormulaConst.Operators.LessThan, new MyDelegate[] { new MyDelegate(this, "LessThan") });
            this.operators.Add(FormulaConst.Operators.Pow, new MyDelegate[]{ new MyDelegate(this,"Pow")});
            this.operators.Add(FormulaConst.Operators.Equal, new MyDelegate[] { new MyDelegate(this, "Equal") });

        }

        public double Pow(double value1, double value2)
        {
            return Math.Pow(value1, value2);
        }
        public double Multiply(double value1, double value2)
        {
            return value1 * value2;
        }
        public double Add(double value1, double value2)
        {
            return value1 + value2;
        }
        public double Divide(double value1, double value2)
        {
            return value1 / value2;
        }
        public double Subtract(double value1, double value2)
        {
            return value1 - value2;
        }
        public double LargerThan(double value1, double value2)
        {
            return value1 > value2 ? 1.0 : 0.0;
        }
        public double LessThan(double value1, double value2)
        {
            return value1 < value2 ? 1.0 : 0.0;
        }
        public double Equal(double value1, double value2)
        {
            return value1 == value2 ? 1.0 : 0.0;
        }
        #endregion Private methods

    }
}
