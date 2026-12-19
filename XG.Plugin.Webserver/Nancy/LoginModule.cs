// 
//  LoginModule.cs
//  This file is part of XG - XDCC Grabscher
//  http://www.larsformella.de/lang/en/portfolio/programme-software/xg
//
//  Author:
//       Lars Formella <ich@larsformella.de>
// 
//  Copyright (c) 2012 Lars Formella
// 
//  This program is free software; you can redistribute it and/or modify
//  it under the terms of the GNU General Public License as published by
//  the Free Software Foundation; either version 2 of the License, or
//  (at your option) any later version.
// 
//  This program is distributed in the hope that it will be useful,
//  but WITHOUT ANY WARRANTY; without even the implied warranty of
//  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
//  GNU General Public License for more details.
// 
//  You should have received a copy of the GNU General Public License
//  along with this program; if not, write to the Free Software
//  Foundation, Inc., 59 Temple Place, Suite 330, Boston, MA 02111-1307 USA
//  

using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using log4net;
using Nancy;
using XG.Plugin.Webserver.V1;

namespace XG.Plugin.Webserver.Nancy
{
	public class LoginModule : NancyModule
	{
		static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

		public LoginModule()
		{
			Post["/login", true] = async(_, ct) =>
			{
				// the hash is 64 characters: one more is enough to tell a longer body
				var buffer = new char[65];
				int length = new StreamReader(Request.Body).ReadBlock(buffer, 0, buffer.Length);
				if (!Auth.FixedTimeEquals(new string(buffer, 0, length), Helper.PasswortHash))
				{
					Log.Warn("login wrong password from " + Request.UserHostAddress);
					await Task.Delay(Auth.FailedLoginDelay);
					return HttpStatusCode.Forbidden;
				}
				// the cookie the new interface sets is HttpOnly, and a browser does not let JavaScript overwrite it:
				// after a restart (new salt) this interface could only log in again if the server sets it
				var response = new Response { StatusCode = HttpStatusCode.OK };
				response.Headers["Set-Cookie"] = Auth.LoginCookie(Helper.PasswortHash, Request.Headers["X-Forwarded-Proto"].FirstOrDefault());
				return response;
			};
		}
	}
}
