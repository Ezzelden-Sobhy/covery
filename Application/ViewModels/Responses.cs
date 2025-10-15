using System.ComponentModel.DataAnnotations;

namespace Application.ViewModels;


public class APIResponse
{
    public string Result { get; set; }
    public string? Msg { get; set; }
    public object? Data { get; set; }
}

public class APIResponse<T>
{
    public string Result { get; set; }
    public string? Msg { get; set; }
    public T? Data { get; set; }
}

public enum APIStatus
{
    [Display(Name = "Approved")]
    Approved = 1,
    [Display(Name = "Pending")]
    Pending = 2,
    [Display(Name = "Canceled")]
    Canceled = 3,
    [Display(Name = "Reject")]
    Reject = 4,
    [Display(Name = "Failed")]
    Failed = 5,
    [Display(Name = "Success")]
    Success = 6,
    [Display(Name = "Already Approved")]
    AlreadyApproved = 8,
    [Display(Name = "Expired")]
    Expired = 9,
    [Display(Name = "Not Exist")]
    NotExist = 10,
}

