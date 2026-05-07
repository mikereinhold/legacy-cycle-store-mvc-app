using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;



public static class UrlExtensions
{
    //URL Helper to return webresource.axd link to embedded resources in an assembly
    public static string WebResource(this IUrlHelper urlHelper, Type type, string resourcePath)
    {
        //System.Web.UI.Page is not available in ASP.NET Core. WebResource.axd is a WebForms concept.
        //Returning an empty string as a stub since embedded resource URL generation via Page is not supported.
        return string.Empty;
    }
}
