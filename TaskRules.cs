public static class TaskRules
{
    public static bool IsValidTitle(string? title) {

    if(string.IsNullOrWhiteSpace(title))
      return false;
    return true;
}
}
