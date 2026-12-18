using System;
using System.Collections;
using System.Text;
using Aspose.Diagram.Internal.Rendering;
namespace Aspose.Diagram.Manipulation
{
    internal class FormulasParser
    {
        VariablesKeeper variables;
        FunctionsKeeper functions;
        OperatorsKeeper operators;

        #region Constructor
        public FormulasParser(VariablesKeeper variables)
        {
            this.variables = variables;
            this.functions = new FunctionsKeeper();
            this.operators = new OperatorsKeeper();
        }
        #endregion Constructor

        #region Public methods
        /// <summary>
        /// Parsing of formula.
        /// </summary>
        /// <param name="ufe"></param>
        /// <param name="parentValue"></param>
        /// <returns></returns>
        public double Parse(UnitFormulaErr ufe, double parentValue)
        {
            double dValue = double.NaN;
            string formula = this.GetClearFormula(ufe);
            if ((formula.Length == 0) ||
                (formula == FormulaConst.NoFormula) ||
                (formula == FormulaConst.Inh))
            {
                return parentValue;
            }
            try
            {
                dValue = this.Parse(formula);
            }
            catch (Exception e)
            {
                return parentValue;
            }
          //protection from wrong parsing in case when some function not supported yet
            return double.IsNaN(dValue) ? parentValue : dValue;
        }

        /// <summary>
        /// Parsing of formula.
        /// </summary>
        /// <param name="ufe"></param>
        /// <returns></returns>
        public string ParseString(Shape shape,UnitFormulaErr ufe)
        {
            string dValue = String.Empty;
            string formula = this.GetClearFormula(ufe);
            if ((formula.Length == 0) ||
                (formula == FormulaConst.NoFormula) ||
                (formula == FormulaConst.Inh))
            {
                return dValue;
            }
            try
            {
                dValue = this.ParseString(shape,formula);
            }
            catch (Exception e)
            {
                return "";
            }
            //protection from wrong parsing in case when some function not supported yet
            return dValue;
        }

        private MeasureConst GetShapeUnit(Shape shape,string formula,int dotindex)
        {
            MeasureConst unit = MeasureConst.Undefined;

            string obj = formula.Substring(0, dotindex);
            string name = formula.Substring(dotindex + 1);
            switch (obj)
            {
                case "Prop":
                    if (shape.Props != null)
                    {
                        Prop prop = shape.Props.GetPropByName(name);
                        if (prop != null)
                            unit = prop.Value.Ufev.Unit;
                    }
                    break;
                case "User":
                    if (shape.Props != null)
                    {
                        User u = shape.Users.GetUserByName(name);
                        if (u != null)
                            unit = u.Value.Ufev.Unit;
                    }
                    break;
            }

            return unit;
        }

        private MeasureConst GetUnit(Shape shape, string formula)
        {
            MeasureConst unit = MeasureConst.Undefined;

            int index = formula.IndexOf("!");
            int dotindex = formula.IndexOf(".");
            if (index != -1)
            {
                string name = formula.Substring(0, index);
                if (shape.Page != null)
                {
                    Shape s = shape.Page.Shapes.GetShape(name);
                    if (dotindex != -1 && s!= null)
                    {
                        unit = GetShapeUnit(shape, formula, dotindex);
                    }
                }
            }
            else
            {
                if (dotindex != -1)
                {
                    unit =GetShapeUnit(shape, formula,dotindex);
                }
            }
            return unit;
        }

        private string ParseString(Shape shape, string formula)
        {
            string result = string.Empty;         
            if (variables.IsContains(formula))
            {
                object v = variables.Values[formula];
                if (v is BOOL)
                {
                    return (BOOL)v == BOOL.True ? "True" : "False";
                }
                else if (v is double || v is long || v is int)
                {
                    return MiscUtils.DoubleToString((double)v);
                }
                else
                {
                    return (string)v;
                }
            }
            if ((formula.StartsWith("-")) &&
                (variables.IsContains(formula.TrimStart(new char[] { '-' }))))
            {
                object v = variables.Values[formula.TrimStart(new char[] { '-' })];
                if (v is string)
                {
                    return (string)v;
                }
                else
                {
                    return MiscUtils.DoubleToString((double)v);
                }
            }
            string function = functions.GetKnownFunction(formula);
            if (this.WholeStringIsFunction(formula))
            {
                MeasureConst unit = MeasureConst.Undefined;
                string param = this.GetStringWithFunctionParams(formula, function);
                string[] prms = param.Split(',');
                if (function == "FORMAT")
                {
                    prms = new string[3];
                    int index = param.IndexOf(',');
                    if (index != -1)
                    {
                        prms[0] = param.Substring(0, index);
                        unit = GetUnit(shape, prms[0]);
                        prms[1] = param.Substring(index+1).Trim('\"');
                        prms[2] = MiscUtils.StringFromMeasure(unit);
                    }
                }
                if (formula.IndexOf('(') != -1)
                    prms = GetStringFromParams(formula, prms);

                string[] ps = this.GetFunctionParamsFromLookupString(prms);

                return functions.CalculateString(function, ps);
                
            }

            ArrayList values = new ArrayList();
            StringBuilder currentValue = new StringBuilder();
            for (int i = 0; i < formula.Length; i++)
            {
                if (formula[i] == '(')
                {
                    int indCloseBracet = GetIndexOfClosingBracet(formula, i);
  
                    string exprInBrackets = formula.Substring(i + 1, indCloseBracet - i - 1);
                    i = indCloseBracet;
                    values.Add(this.Parse(exprInBrackets));
                }
                else if ((i > 0) //to prevent situation -2.547*Width
                         && (operators.IsOperator(formula[i].ToString())) //is it operator?
                         && (!operators.IsOperator(formula[i - 1].ToString())) //to prevent situation Width*-2.547
                         && (formula[i - 1] != '(') //to prevent situation(-2.547*Width)
                         && (formula[i - 1] != 'E')) //to prevent situation 2.81617063841255E-05
                {
                    if (currentValue.Length > 0)
                    {
                        values.Add(currentValue.ToString());
                    }
                    values.Add(formula[i].ToString());
                    currentValue.Remove(0, currentValue.Length);
                }
                else
                {
                    currentValue.Append(formula[i]);
                }
                function = functions.GetKnownFunction(currentValue.ToString());
                if (function.Length > 0)
                {
                    int indCloseBracet = GetIndexOfClosingBracet(formula, i + 1);
                    string wholeStringFunction = function
                                                 + formula.Substring(i + 1, indCloseBracet - i);
                    string stringWithParams = GetStringWithFunctionParams(wholeStringFunction, function);
                    string[] prms = stringWithParams.Split(',');
                    if (stringWithParams.IndexOf('(') != -1)
                    {
                        prms = GetStringFromParams(stringWithParams, prms);
                    }

                    string[] sPrms = this.GetStringFunctionParams(prms);
                    i = indCloseBracet;
                    if (function == "IF" && sPrms.Length == 3)
                    {
                        if (MiscUtils.ParseDouble(sPrms[0]) >= 1)
                        {
                            result = sPrms[1];
                        }
                        else
                        {
                            result = sPrms[2];
                        }
                    }
                    else
                    {
                        return functions.CalculateString(function, sPrms);
                    }
                }
            }
            if (currentValue.Length > 0)
            {
                string value = currentValue.ToString().Replace(".Value", "");
                int firstIndex = value.IndexOf("\"&");
                int index = value.LastIndexOf("&\"");

                if (index != -1)
                {
                    string[] strs = value.Split(new char[] {'&','\"' });
                    string[] fPrms = this.GetStringFunctionParams(strs);
                    foreach(string str in fPrms)
                    {
                        result += str;
                    }
                }

                values.Add(currentValue.ToString());
            }
            return result;



        }
        /// <summary>
        /// indicate is simple formula or not
        /// </summary>
        public static bool IsSimpleFormula(String formula)
        {
            bool result = false;
            if (formula.Length == 0)
            {
                return true;
            }

            String mm = formula.Substring(0, formula.Length -2);
            if (MiscUtils.IsNumber(mm))
            {
                return true; 
            }

            if (mm.IndexOf("User") != -1) 
            {
                return true;
            }


            return result;
        }

        /// <summary>
        /// Parsing of page formula.
        /// </summary>
        public static double ParseFormula(String formula)
        {
            double value = 0;
            string[] f = formula.Split(' ');
            if (f.Length == 4)
            {
                if (f[1] == "ft" && f[3] == "in")
                {
                    value =MiscUtils.ParseDouble( f[0]) * ConvertUtilCore.FeetPerInch + MiscUtils.ParseDouble( f[2]) ;
                }

            }
            else if (f.Length == 2)
            {
                if (f[1] == "ft")
                {
                    value = MiscUtils.ParseDouble(f[0]) * ConvertUtilCore.FeetPerInch ;
                }
                else if (f[1] == "in")
                {
                    value = MiscUtils.ParseDouble(f[0]);
                }
                else if (f[1] == "pt")
                {
                    value = MiscUtils.ParseDouble(f[0])/ConvertUtilCore.PointsPerInch;
                }
            }
            return value;

        }


        #endregion Public methods

        #region Private methods

        private string GetClearFormula(UnitFormulaErr ufe)
        {
            string formula = ufe.F.TrimStart('=');
            string unit = ufe.Unit.ToString();
            formula = GetStringWithFunctionParams(formula,"GUARD");
            int index = formula.IndexOf("GUARD") ;
            if (index != -1)
            {
                formula = formula.Substring(0, index) + formula.Substring(index + 5);
            }
            index = formula.IndexOf("IN");
  
            if (index >0)
            {
                String before = formula.Substring(index - 1, 1);
                if (MiscUtils.IsNumber(before))
                {
                    unit = "IN";
                }
            }
            if (MiscUtils.Contains(formula, unit, false))
            {
                if (unit == FormulaConst.MM)
                {
                    string sValue = formula.Substring(0, formula.IndexOf(unit));
                    string restFormula = formula.Substring(formula.IndexOf(unit) + unit.Length);
                    double dValue;
                    if (MiscUtils.TryParse(sValue, out dValue))
                    {
                        dValue = MathUtil.MilimetersToInh(dValue);
                    }
                    else
                    {
                        return formula.Replace("&amp;", "&");
                    }
                    formula = dValue.ToString() + restFormula;
                }
                else
                {
                    if ((formula.ToUpper().IndexOf("MIN") != -1 && unit.ToUpper() == "IN") || (unit.ToUpper() == "STR"))//NET 51434
                    {
                        return formula.Replace("&amp;", "&");                
                    }
                    formula = formula.Remove(formula.IndexOf(unit), unit.Length);
                }
            }
            return formula.Replace("&amp;", "&");
        }

        private string GetStringWithFunctionParams(string formula, 
            string funcName)
        {
            if (formula.StartsWith(funcName))
            {
                formula = formula.Remove(0,funcName.Length);
                formula = GetExpressionFromBracets(formula);
            }
            return formula;
        }

        private string GetExpressionFromBracets(string expr)
        {
            int count = 0;
            int index = 0;
            String temp = "";
            if (expr.StartsWith("(") && expr.EndsWith(")"))
            {
                for (int i = 0; i < expr.Length; i++)
                {
                    char ch = expr[i];
                    if (ch == '(')
                    {
                        count++;
                    }
                    else if (ch == ')')
                    {
                        count--;
                    }
                    if (count == 0)
                    {
                        temp = expr.Substring(1, i-1);
                        index = i;
                        break;
                    }
                }
            }
            expr = temp + expr.Substring(index + 1); 
            return expr;
        }

        private bool WholeStringIsFunction(string formula)
        {
            string function = functions.GetKnownFunction(formula);
            if ((function.Length > 0)
                && (formula.IndexOf(")") == formula.Length - 1))
            {
                return true;
            }
            else
                return false;
        }

        internal static int GetIndexOfClosingBracet(string formula, int indStartBracet)
        {
            int index = 0;
            int countOfBracet = 0;
            for (int i = indStartBracet; i < formula.Length; i++)
            {
                if (formula[i] == '(')
                    countOfBracet++;
                if (formula[i] == ')')
                    countOfBracet--;
                if (countOfBracet == 0)
                {
                    index = i;
                    break;
                }
            }
            return index;
        }

        public double Parse(string formula)
        {
    
            double result;
            if (MiscUtils.TryParse(formula, out result))
            {
              return result;
            }
            if (variables.IsContains(formula))
            {
              return (double) variables.Values[formula];
            }
            if ((formula.StartsWith("-")) &&
                (variables.IsContains(formula.TrimStart(new char[] {'-'}))))
            {
              return -(double) variables.Values[formula.TrimStart(new char[] {'-'})];
            }
            string function = functions.GetKnownFunction(formula);
            if (this.WholeStringIsFunction(formula))
            {
              string[] prms = this.GetStringWithFunctionParams(formula, function).Split(',');
              if (formula.IndexOf('(') != -1)
                prms = GetStringFromParams(formula, prms);
              if (function == "LOOKUP" || function == "STRSAME")
              {
                  string[] ps = this.GetFunctionParamsFromLookupString(prms);

                  return functions.Calculate(function, ps);
              }
              else
              {
                  double[] doublePrms = this.GetFunctionParamsFromString(prms);
                    foreach (double v in doublePrms)
                    {
                        if(double.IsNaN(v) && function != "IF")
                        {
                            return double.NaN;
                        }
                    }

                  return functions.Calculate(function, doublePrms);
              }
            }

            ArrayList values = new ArrayList();
            StringBuilder currentValue = new StringBuilder();
            for (int i = 0; i < formula.Length; i++)
            {
              if (formula[i] == '(')
              {
                int indCloseBracet =GetIndexOfClosingBracet(formula, i);

                string exprInBrackets = formula.Substring(i + 1, indCloseBracet - i - 1);
                i = indCloseBracet;
                values.Add(this.Parse(exprInBrackets));
              }
              else if ((i > 0) //to prevent situation -2.547*Width
                       && (operators.IsOperator(formula[i].ToString())) //is it operator?
                       && (!operators.IsOperator(formula[i - 1].ToString())) //to prevent situation Width*-2.547
                       && (formula[i - 1] != '(') //to prevent situation(-2.547*Width)
                       && (formula[i - 1] != 'E')) //to prevent situation 2.81617063841255E-05
              {
                if (currentValue.Length > 0)
                {
                  values.Add(currentValue.ToString().Trim());
                }
                values.Add(formula[i].ToString().Trim());
                currentValue.Remove(0, currentValue.Length);
              }
              else
              {
                currentValue.Append(formula[i]);
              }
              function = functions.GetKnownFunction(currentValue.ToString());
              if (function.Length > 0)
              {
                int indCloseBracet = GetIndexOfClosingBracet(formula, i + 1);
                string wholeStringFunction = function
                                             + formula.Substring(i + 1, indCloseBracet - i);
                string stringWithParams = GetStringWithFunctionParams(wholeStringFunction, function);
                string[] prms = stringWithParams.Split(',');         

                if (stringWithParams.IndexOf('(') != -1)
                {
                  prms = GetStringFromParams(stringWithParams, prms);
                }

                if (function == "LOOKUP")
                {
                    string[] ps = this.GetFunctionParamsFromLookupString(prms);
                    i = indCloseBracet;
                    values.Add(functions.Calculate(function, ps));
                }
                else
                {
                    double[] doublePrms = this.GetFunctionParamsFromString(prms);
                    i = indCloseBracet;
                    values.Add(functions.Calculate(function, doublePrms));
                }
                currentValue.Remove(0, currentValue.Length);
              }
            }
            if (currentValue.Length > 0)
              values.Add(currentValue.ToString().Trim());
            return ReCalculate(values);
          
     

        }
        private string[] GetStringFromParams(string stringWithParams,string[] prms)
        {
            int count = 0;
            string item = "";

            ArrayList list = new ArrayList();
            for (int i = 0; i < prms.Length; i++)
            {
                count += GetBracketCountOfString(prms[i]);
                if(count == 0)
                {
                    item += prms[i];
                    list.Add(item);
                    item = "";
                }
                else
                {
                    item += prms[i] + ',';
                }
            }

            string[] outs = new string[list.Count];
            for (int i = 0; i < list.Count; i++)
            {
                outs[i] = (string)list[i];
            }

            return outs;
        }
        private int GetBracketCountOfString(string str)
        {
            int count = 0;
            for (int i = 0; i < str.Length; i++)
            {
                if (str[i] == '(')
                {
                    count++;
                }
                else if(str[i] == ')')
                {
                    count--;
                }
            }
            return count;
        }
        private string[] GetStringFunctionParams(string[] prms)
        {
            string[] result = new string[prms.Length];
            for (int i = 0; i < prms.Length; i++)
            {
                if (variables.IsContains(prms[i]))
                {
                    object prm = variables.Values[prms[i]];
                    if (prm is BOOL)
                    {
                        result[i] = (((BOOL)prm) == BOOL.True) ? "1" : "0";
                    }
                    else if(prm is double || prm is long ||prm is int)
                    {
                        result[i] = MiscUtils.DoubleToString((double)prm);
                    }
                    else 
                    {
                        result[i] = (string)prm;
                    }
                }
                else if (variables.IsContains(prms[i] + ".Value"))
                {
                    object prm = variables.Values[prms[i] + ".Value"];
                    if (prm is BOOL)
                    {
                        result[i] = (((BOOL)prm) == BOOL.True) ? "1" : "0";
                    }
                    else if (prm is double || prm is long || prm is int)
                    {
                        result[i] = MiscUtils.DoubleToString((double)prm);
                    }
                    else
                    {
                        result[i] = (string)prm;
                    }                  
                }
                else
                {
                    if (this.WholeStringIsFunction(prms[i]))
                    {
                        string value = prms[i].Replace(".Value", "");
                        string function = functions.GetKnownFunction(value);
                        string[] prmss = this.GetStringWithFunctionParams(value, function).Split(',');
                        for (int j = 0; j < prmss.Length;j++ )
                        {
                            if (variables.IsContains(prmss[j]))
                            {
                                object prm = variables.Values[prmss[j]];
                                if (prm is BOOL)
                                {
                                    prmss[j] = (((BOOL)prm) == BOOL.True) ? "1" : "0";
                                }
                                else if (prm is double || prm is long || prm is int)
                                {
                                    prmss[j] = MiscUtils.DoubleToString((double)prm);
                                }
                                else
                                {
                                    prmss[j] = (string)prm;
                                }                               
                            }
                        }
                        result[i] = MiscUtils.DoubleToString(functions.Refresh(function, prmss));
                    }
                    else if (prms[i].IndexOf(".Value") != -1)
                    {
                        string value = prms[i].Replace(".Value", "");
                        if (variables.IsContains(value))
                        {
                            object prm = variables.Values[value];
                            if (prm is BOOL)
                            {
                                result[i] = (((BOOL)prm) == BOOL.True) ? "1" : "0";
                            }
                            else if (prm is double || prm is long || prm is int)
                            {
                                result[i] = MiscUtils.DoubleToString((double)prm);
                            }
                            else
                            {
                                result[i] = (string)prm;
                            }                           
                        }                      
                        else
                        {
                            result[i] = prms[i];
                        }
                    }                   
                    else
                    {

                        result[i] = prms[i].Replace("\"","");
                    }

                }

            }
            return result;
        }

        private string[] GetFunctionParamsFromLookupString(string[] prms)
        {
            string[] result = new string[prms.Length];
            for (int i = 0; i < prms.Length; i++)
            {
                if (variables.IsContains(prms[i]))
                {
                    object prm = variables.Values[prms[i]];
                    if (prm is BOOL)
                    {
                        result[i] = (((BOOL)prm) == BOOL.True) ? "1" : "0";
                    }
                    else if (prm is double || prm is long || prm is int)
                    {
                        result[i] = MiscUtils.DoubleToString((double)prm);
                    }
                    else
                    {
                        result[i] = (string)prm;
                    }

                }
                else
                {
                    result[i] = prms[i].Trim('\"');
                }
            }
            return result;
        }
        private double[] GetFunctionParamsFromString(string[] prms)
        {
            double[] result = new double[prms.Length];
            for (int i = 0; i < prms.Length; i++)
			{
                    double dValue = 0;
                    if (MiscUtils.TryParse(prms[i], out dValue))
                    {
                        result[i] = dValue;
                    }
                    else if(variables.IsContains(prms[i]))
                    {
                        if (variables.Values[prms[i]] is BOOL)
                        {
                            result[i] = (((BOOL)variables.Values[prms[i]])== BOOL.True)?1:0;
                        }
                        else
                        {
                            result[i] = (double)variables.Values[prms[i]];
                        }
                    }
                    else
                        result[i] = this.Parse(prms[i]);
			}
            return result;
        }

        private double ReCalculate(ArrayList values)
        {
            bool isDiv = false;
            if (values.Count == 1)
            {
                return this.ParseOneValue(values, 0);
            }
            if ((values.Count < 3) || !MiscUtils.IsOdd(values.Count))
            {
                if (values.Count == 2 && (string)values[1] == "SETATREF")
                {
                    return (double)values[0];
                }
                else if (values.Count == 2 && (string)values[1] == "-")
                {
                    return -(double)values[0];
                }
                return double.NaN;     
            }
            while (values.Count > 1)
            {
                for (int i = 0; i < values.Count; i++)
                {
                    int existsMaxPriority = operators.GetMaxPriority(values.ToArray());
                    if (operators.IsOperator(values[i].ToString())
                        &&
                        (operators.GetPriority(values[i].ToString()) == existsMaxPriority))
                    {
                        double value1; double value2;

                        if (values[i].ToString() == "/")
                        {                            
                           string n = values[i + 1].ToString(); 
                            if(n.EndsWith("MM"))
                            {
                                isDiv = true;
                                values[i + 1] = n.Substring(0,n.Length-2);
                            }
                        }
                        value1 = ParseOneValue(values, i - 1);
                        if (double.IsNaN(value1)|| value1 == double.MinValue)
                            return double.NaN;

                        value2 = ParseOneValue(values, i + 1);
                        if (double.IsNaN(value2) || value1 == double.MinValue)
                            return double.NaN;

                        double value = operators.Calculate(values[i].ToString(),
                            value1, value2);

                        if(isDiv)
                        {
                            value /=  ConvertUtilCore.MmPerInch;
                        }
                        if (double.IsInfinity(value))
                            return double.NaN;
                        values.Insert(i + 2, value);
                        values.RemoveAt(i - 1);
                        values.RemoveAt(i - 1);
                        values.RemoveAt(i - 1);
                    }
                    else
                    {
                        if (values[i] is double)
                        {
                            if (double.IsNaN((double)values[i]))
                            {
                                return double.NaN;
                            }
                        }
                    }
                }
            }
            return (double)values[0];
        }

        private double ParseOneValue(ArrayList values, int index)
        {
            double result;
            if (variables.IsContains(values[index].ToString()))
            {
                result = (double)variables.Values[values[index].ToString()]; ;
            }
            else
            {
                string str = values[index].ToString();
                if (str.ToUpper().IndexOf("MM") != -1)
                {
                    str = str.Substring(0, str.ToUpper().IndexOf("MM"));
                    MiscUtils.TryParse(str, out result);
                    return result / ConvertUtilCore.MmPerInch;
                }
                else if (str.ToUpper().IndexOf("IN") != -1)
                {
                    str = str.Substring(0, str.ToUpper().IndexOf("IN"));
                    MiscUtils.TryParse(str, out result);
                    return result;
                }
                else if (str.ToUpper().IndexOf("DEG") != -1)
                {
                    str = str.Substring(0, str.ToUpper().IndexOf("DEG"));
                    MiscUtils.TryParse(str, out result);

                    return MathUtil.DegreesToRadians(result);
                }
                else if (str.ToUpper() == "TRUE")
                {
                    return 1;
                }
                else if (str.ToUpper() == "FALSE")
                {
                    return 0;
                }
                MiscUtils.TryParse(str, out result);
            }
            return result;
        }

        #endregion Private methods

    }
}
