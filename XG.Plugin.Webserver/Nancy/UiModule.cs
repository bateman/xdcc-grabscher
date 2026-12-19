//
//  UiModule.cs
//  This file is part of XDCCGetarr, a fork of XG - XDCC Grabscher
//  https://github.com/bateman/xdccgetarr
//
//  This program is free software: you can redistribute it and/or modify
//  it under the terms of the GNU General Public License as published by
//  the Free Software Foundation, either version 3 of the License, or
//  (at your option) any later version.
//
//  This program is distributed in the hope that it will be useful,
//  but WITHOUT ANY WARRANTY; without even the implied warranty of
//  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
//  GNU General Public License for more details.
//
//  You should have received a copy of the GNU General Public License
//  along with this program. If not, see <https://www.gnu.org/licenses/>.
//

using System;
using System.IO;
using Nancy;
using Nancy.Responses;

namespace XG.Plugin.Webserver.Nancy
{
	// The new web interface, built from ui/ into the image's ui folder and served
	// under /v2 next to the old one. Its files come from the static convention in
	// CustomBootstrapper; any other /v2 path is a page of the single-page app and
	// gets its index.html. The files hold no secret: the data needs the login.
	public class UiModule : NancyModule
	{
		public const string BasePath = "/v2";
		public const string Folder = "ui";

		public UiModule()
		{
			Get[BasePath] = _ => Index();
			Get[BasePath + "/{path*}"] = _ => Index();
		}

		Response Index()
		{
			var file = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Folder, "index.html");
			if (!File.Exists(file))
			{
				return HttpStatusCode.NotFound;
			}
			var response = new GenericFileResponse(file, "text/html");
			response.Headers["Cache-Control"] = "no-cache";
			return response;
		}
	}
}
