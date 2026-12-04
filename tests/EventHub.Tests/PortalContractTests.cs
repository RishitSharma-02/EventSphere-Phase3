using System.Text.Json;
using Xunit;
namespace EventHub.Tests;

public sealed partial class CoreApiTests
{
    [Fact]
    public async Task Directory_filters_are_applied_before_paging_and_require_admin()
    {
        var admin = await Admin();
        var person = await Person();
        string path = "admin/users?role=Participant&isActive=true&pageSize=1&search=" + Uri.EscapeDataString(person.User.Email);
        var result = await Call("GET",path,admin);
        Assert.Equal(1,result.GetProperty("total").GetInt32());
        Assert.Equal(person.User.Id,Id(result.GetProperty("items")[0]));
        Assert.Equal(0,(await Call("GET",path.Replace("true","false"),admin)).GetProperty("total").GetInt32());
        Assert.Equal(0,(await Call("GET",path.Replace("Participant","Super%20Admin"),admin)).GetProperty("total").GetInt32());
        await Call("GET",path,person,expected:403);
    }
    [Fact]
    public async Task Catalogue_membership_is_private_and_follows_promotion_and_cancellation()
    {
        var (_,id,input)=await Event(1);
        var first=await Person(); var second=await Person(); var stranger=await Person();
        var a=await Book(id,first);var b=await Book(id,second);
        var mine=await Call("GET","events?categoryId="+input["categoryId"],second);
        Assert.Equal("Waitlisted",mine.GetProperty("items")[0].GetProperty("myBookingStatus").GetString());
        Assert.Equal(Id(b),mine.GetProperty("items")[0].GetProperty("myBookingId").GetGuid());
        Assert.Equal(JsonValueKind.Null,(await Call("GET",$"events/{id}",stranger)).GetProperty("myBookingId").ValueKind);
        await Cancel(id,a,first);
        Assert.Equal("Confirmed",(await Call("GET",$"events/{id}",second)).GetProperty("myBookingStatus").GetString());
        Assert.Equal(JsonValueKind.Null,(await Call("GET",$"events/{id}",first)).GetProperty("myBookingStatus").ValueKind);
    }
}
