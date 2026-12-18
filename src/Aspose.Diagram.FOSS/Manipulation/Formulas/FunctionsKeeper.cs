using System;
using System.Collections;
using Aspose.Diagram.Internal.Rendering;

namespace Aspose.Diagram.Manipulation
{
    internal class FunctionsKeeper
    {
        Hashtable functions;
        
        public FunctionsKeeper()
        {
            functions = new Hashtable();
            Init();
        }

        private void Init()
        {
            this.functions.Add(FormulaConst.Functions.ABS, new MyDelegate[]{ new MyDelegate(this,"ABS")});
            this.functions.Add(FormulaConst.Functions.SIGN, new MyDelegate[]{ new MyDelegate(this,"SIGN")});
            this.functions.Add(FormulaConst.Functions.MAX, new MyDelegate[]{ new MyDelegate(this,"MAX")});
            this.functions.Add(FormulaConst.Functions.MIN, new MyDelegate[]{ new MyDelegate(this,"MIN")});
            this.functions.Add(FormulaConst.Functions.SQRT, new MyDelegate[]{ new MyDelegate(this,"SQRT")});
            this.functions.Add(FormulaConst.Functions.SIN, new MyDelegate[]{ new MyDelegate(this,"SIN")});
            this.functions.Add(FormulaConst.Functions.COS, new MyDelegate[]{ new MyDelegate(this,"COS")});
            this.functions.Add(FormulaConst.Functions.ACOS, new MyDelegate[] { new MyDelegate(this, "ACOS") });
            this.functions.Add(FormulaConst.Functions.ATAN2, new MyDelegate[]{ new MyDelegate(this,"ATAN2")});
            this.functions.Add(FormulaConst.Functions.TAN, new MyDelegate[] { new MyDelegate(this, "TAN") });
            this.functions.Add(FormulaConst.Functions.IF, new MyDelegate[] { new MyDelegate(this, "IF") });
            this.functions.Add(FormulaConst.Functions.OR, new MyDelegate[] { new MyDelegate(this, "OR") });
            this.functions.Add(FormulaConst.Functions.AND, new MyDelegate[] { new MyDelegate(this, "AND") });
            this.functions.Add(FormulaConst.Functions.BITAND, new MyDelegate[] { new MyDelegate(this, "BITAND") });
            this.functions.Add(FormulaConst.Functions.NOT, new MyDelegate[] { new MyDelegate(this, "NOT") });

            this.functions.Add(FormulaConst.Functions.BOUND, new MyDelegate[] { new MyDelegate(this, "BOUND") });

            this.functions.Add(FormulaConst.Functions.STRSAME, new MyDelegate[] { new MyDelegate(this, "STRSAME") });

            this.functions.Add(FormulaConst.Functions.LOOKUP, new MyDelegate[] { new MyDelegate(this, "LOOKUP") });

            this.functions.Add(FormulaConst.Functions.INDEX, new MyDelegate[] { new MyDelegate(this, "INDEX") });

            this.functions.Add(FormulaConst.Functions.FORMAT, new MyDelegate[] { new MyDelegate(this, "FORMAT") });
        }


        public string GetKnownFunction(string formula)
        {
            foreach (object itemFunc in this.functions.Keys)
            {
                if (formula.StartsWith((string)itemFunc))
                    return (string)itemFunc;
            }
            return String.Empty;
        }
        public double STRSAME(string[] args)
        {
            return (args[0].Equals(args[1].TrimStart('\"').TrimEnd('\"'))) ? 1 : 0;
        }
        public double BITAND(double[] args)
        {
            return ((byte)args[0]&(byte)args[1]);
        }
        public double NOT(double[] args)
        {
            return args[0] == 1 ?0:1;
        }
        public double OR(double[] args)
        {
            return (args[0] == 1 || args[1] == 1) ? 1 : 0;
        }
        public double AND(double[] args)
        {
            return (args[0] == 1 && args[1] == 1) ? 1 : 0;
        }


        public Object IF(Object[] args)
        {
            if (args[1] is double)
            {
                return ((double)args[0] == 1) ? (double)args[1] : (double)args[2];
            }
            else
            {
                return ((string)args[0] == "True") ? (string)args[1] : (string)args[2];
            }
        }

        public double SIGN(double[] args)
        {
            if (args[0] > 0)
                return 1;
            else if (args[0] < 0)
                return -1;
            else
                return 0;
        }

        public double ATAN2(double[] args)
        {
            return Math.Atan2(args[0], args[1]);
        }

        public double SIN(double[] args)
        {
            return Math.Sin(args[0]);
        }

        public double COS(double[] args)
        {
            return Math.Cos(args[0]);
        }
        public double ACOS(double[] args)
        {
            return Math.Acos(args[0]);
        }
        public double TAN(double[] args)
        {
            return Math.Tan(args[0]);
        }

        public double SQRT(double[] args)
        {
            return Math.Sqrt(args[0]);
        }

        public double ABS(double[] args)
        {
            return Math.Abs(args[0]);
        }

        public double MAX(double[] args)
        {
            double result = double.MinValue;
            foreach (double item in args)
            {
                result = Math.Max(result, item);
            }
            return result;
        }

        public string INDEX(string[] args)
        {
            if(MiscUtils.IsNumber(args[0]) && args.Length == 2)
            {
                int index = Pal.PalFormatter.ParseInt(args[0]);
                string str = args[1];
                string[] result = str.Split(';');

                return result[index];
            }
            return "";
        }


        

        public double LOOKUP(string[] args)
        {
            double result = double.MaxValue;
            if (args.Length == 2) //split default ";"
            {
                string[] strs = args[1].Split(';');
                for (int i = 0; i < strs.Length; i++)
                {
                    String str = strs[i];
                    if (str == args[0])
                    {
                        return i;
                    }
                }
                return double.NaN;
            }
            else if (args.Length == 3)
            {
                string[] strs = args[1].Split(args[2].ToCharArray());
                for (int i = 0; i < strs.Length;i++ )
                {
                    String str = strs[i];
                    if (str == args[0])
                    {
                        return i;
                    }
                }
                return double.NaN;
            }
            return result;
        }

        public double MIN(double[] args)
        {
            double result = double.MaxValue;
            foreach (double item in args)
            {
                result = Math.Min(result, item);
            }
            return result;
        }

        public double BOUND(double[] args)
        {
            if (args == null || args.Length != 5)
                return args[0];

            double expr = args[0];
            double min = args[1];
            bool fixedFlag = args[2] != 0;
            bool ignoreNeg = args[3] != 0;
            double max = args[4];

            // If fixed is true, then expr is used as-is (no clamping)
            if (fixedFlag)
                return expr;

            // If ignoreNeg is true and expr is negative, return 0 (not relevant here usually)
            if (ignoreNeg && expr < 0)
                return 0;

            // Clamp expr to [min, max]
            if (expr < min)
                return min;
            if (expr > max)
                return max;
            return expr;
        }

        public string CalculateString(string key, string[] prms)
        {
            if (functions.ContainsKey(key))
            {
                MyDelegate[] dg = (MyDelegate[])functions[key];
                try
                {
                    Object[] args = { prms };
                    return (string)dg[0].Method.Invoke(dg[0].Target, args);
                }
                catch (Exception exc)
                {
                    throw exc;
                }
            }
            return "";
        }


        public double Calculate(string key, string[] prms)
        {
            if (functions.ContainsKey(key))
            {
                MyDelegate[] dg = (MyDelegate[])functions[key];
                try
                {
                    Object[] args = { prms };
                    return (double)dg[0].Method.Invoke(dg[0].Target, args);
                }
                catch (Exception exc)
                {
                    throw exc;
                }
            }
            return double.NaN;
        }

        public double Calculate(string key, double[] prms)
        {
            if (functions.ContainsKey(key))
            {
                MyDelegate[] dg = (MyDelegate[])functions[key];
                try
                {
                    Object[] args = {prms};
                    if(key == "IF")
                    {
                        if(prms.Length < 3)
                        {
                            return double.NaN;
                        }
                        return (prms[0] == 1) ? prms[1] : prms[2];
                    }
                    if (double.IsNaN(prms[0]))
                        return double.NaN;
                    return (double)dg[0].Method.Invoke(dg[0].Target, args);
                }
                catch (Exception exc)
                {
                    throw exc;
                }
            }
            return double.NaN;
        }

        public double Refresh(string key, string[] prms)
        {
            if (functions.ContainsKey(key))
            {
                MyDelegate[] dg = (MyDelegate[])functions[key];
                try
                {
                    Object[] args = { prms };
                    return (double)dg[0].Method.Invoke(dg[0].Target, args);
                }
                catch (Exception exc)
                {
                    throw exc;
                }
            }
            return double.NaN;
        }
    }
}
