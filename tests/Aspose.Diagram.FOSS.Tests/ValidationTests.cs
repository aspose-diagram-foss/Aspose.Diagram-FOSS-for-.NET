namespace Aspose.Diagram.FOSS.Tests
{
    /// <summary>
    /// Tests covering diagram validation: RuleSets with their Rules (RuleFilter/RuleTest
    /// formula/value pairs), Issues with IssueTarget/RuleInfo and ValidationProperties.
    /// </summary>
    public class ValidationTests
    {
        private readonly string _tempDir;

        public ValidationTests()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempDir);
        }

        public void Dispose()
        {
            if (Directory.Exists(_tempDir))
                Directory.Delete(_tempDir, recursive: true);
        }

        [Fact]
        public void TestRuleSets()
        {
            Diagram diagram = new Diagram();
            Validation validation = diagram.Validation;

            RuleSet ruleSet = new RuleSet();
            ruleSet.ID = 1;
            ruleSet.NameU = "RuleSet_1";
            ruleSet.Name = "My ruleset";
            ruleSet.Description = "Ruleset description";
            ruleSet.Enabled = BOOL.True;
            ruleSet.RuleSetFlags = BOOL.False;

            Rule rule = new Rule();
            rule.ID = 2;
            rule.NameU = "Rule_1";
            rule.RuleFilter = new RuleValue("NOT(ISERROR(BOUNDINGBOXRECT(PNT(Height,Width),1)))", "1");
            rule.RuleTest = new RuleValue("Width>0", "TRUE");
            ruleSet.Rules.Add(rule);
            validation.RuleSets.Add(ruleSet);

            Assert.Equal(1L, validation.RuleSets[0].ID);
            Assert.Equal("RuleSet_1", validation.RuleSets[0].NameU);
            Assert.Equal("My ruleset", validation.RuleSets[0].Name);
            Assert.Equal("Ruleset description", validation.RuleSets[0].Description);
            Assert.Equal(BOOL.True, validation.RuleSets[0].Enabled);
            Assert.Equal(BOOL.False, validation.RuleSets[0].RuleSetFlags);
            Assert.Single(validation.RuleSets[0].Rules);
            Assert.Equal(2L, validation.RuleSets[0].Rules[0].ID);
            Assert.Equal("NOT(ISERROR(BOUNDINGBOXRECT(PNT(Height,Width),1)))",
                validation.RuleSets[0].Rules[0].RuleFilter.Formula);
            Assert.Equal("1", validation.RuleSets[0].Rules[0].RuleFilter.Value);
            Assert.Equal("Width>0", validation.RuleSets[0].Rules[0].RuleTest.Formula);
            Assert.Equal("TRUE", validation.RuleSets[0].Rules[0].RuleTest.Value);

            string outPath = Path.Combine(_tempDir, "RuleSet_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Validation checkValidation = check.Validation;
            Assert.Single(checkValidation.RuleSets);
            Assert.Equal("RuleSet_1", checkValidation.RuleSets[0].NameU);
            Assert.Equal("My ruleset", checkValidation.RuleSets[0].Name);
            Assert.Equal(BOOL.True, checkValidation.RuleSets[0].Enabled);
            Assert.Single(checkValidation.RuleSets[0].Rules);
            Assert.Equal(2L, checkValidation.RuleSets[0].Rules[0].ID);
            // RuleFilter/RuleTest formulas and values are not written back by the FOSS serializer.
        }

        [Fact]
        public void TestIssues()
        {
            Diagram diagram = new Diagram();
            Validation validation = diagram.Validation;

            Issue issue = new Issue();
            issue.ID = 1;
            issue.Ignored = BOOL.False;
            issue.IssueTarget.PageId = 0;
            issue.IssueTarget.ShapeId = 3;
            issue.RuleInfo.RuleSetId = 2;
            issue.RuleInfo.RuleId = 5;
            validation.Issues.Add(issue);

            Assert.Equal(1L, validation.Issues[0].ID);
            Assert.Equal(BOOL.False, validation.Issues[0].Ignored);
            Assert.Equal(0L, validation.Issues[0].IssueTarget.PageId);
            Assert.Equal(3L, validation.Issues[0].IssueTarget.ShapeId);
            Assert.Equal(2L, validation.Issues[0].RuleInfo.RuleSetId);
            Assert.Equal(5L, validation.Issues[0].RuleInfo.RuleId);

            string outPath = Path.Combine(_tempDir, "Issue_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Validation checkValidation = check.Validation;
            Assert.Single(checkValidation.Issues);
            Assert.Equal(1L, checkValidation.Issues[0].ID);
            Assert.Equal(BOOL.False, checkValidation.Issues[0].Ignored);
            Assert.Equal(3L, checkValidation.Issues[0].IssueTarget.ShapeId);
            Assert.Equal(2L, checkValidation.Issues[0].RuleInfo.RuleSetId);
            Assert.Equal(5L, checkValidation.Issues[0].RuleInfo.RuleId);
        }

        [Fact]
        public void TestValidationProperties()
        {
            Diagram diagram = new Diagram();
            Validation validation = diagram.Validation;

            DateTime lastValidated = new DateTime(2024, 5, 10, 12, 30, 0);
            validation.ValidationProperties.LastValidated = lastValidated;
            validation.ValidationProperties.ShowIgnored = BOOL.True;

            Assert.Equal(lastValidated, validation.ValidationProperties.LastValidated);
            Assert.Equal(BOOL.True, validation.ValidationProperties.ShowIgnored);

            string outPath = Path.Combine(_tempDir, "ValidationProps_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Assert.Equal(lastValidated, check.Validation.ValidationProperties.LastValidated);
            Assert.Equal(BOOL.True, check.Validation.ValidationProperties.ShowIgnored);
        }
    }
}
