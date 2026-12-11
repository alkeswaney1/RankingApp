using System;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
public class User
{
    public string? Username{get;set;}
    public string? Password{get;set;}
    public int Id{get;set;}
}