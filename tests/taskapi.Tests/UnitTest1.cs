public class TaskRulesTests
{
    [Theory]
    [InlineData("Learn CI", true)]
    [InlineData("", false)]
    [InlineData("   ", false)]
    public void Checks_title(string title, bool expected)
        => Assert.Equal(expected, TaskRules.IsValidTitle(title));
}
