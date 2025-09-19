using System;
using System.Collections.Generic;
using System.Text;

namespace CPP.Data.Business.CustomerLogins {
    public static class LoginEmailTemplate {
        public static string Generate(string email, string password) {
            string msg = "<div>Thank you for choosing the Compliance Protection Plan™ to manage your compliance needs. As a new user to this account, you now have exclusive access to our compliance website to manage your account anytime, anywhere. Below is your username and password to access your website:   <br /> <br />";

            msg += "<div style='text-align: center'>Your site: <a href='https://www.complianceprotectionplan.com'>www.complianceprotectionplan.com</a><br /> Your username: <b>" +  email + "</b><br />Your password: <b>" + password + "</b><br /></div><br /> <br />";

            msg += "Before getting started, we suggest you start by reviewing <a href='https://www.complianceprotectionplan.com/pdfs/CPP-Site-Guide.pdf'>Our CPP Site Guide</a>.  We recommend you link to this document for faster access in the future.  This guide will walk you through all of the main functionality of the CPP website.<br /> <br />";
            msg += "The compliance website allows you to:   <br /> <br />";
            msg += "<ul style='margin-top:0' type='disc'>";
                msg += "<li>View active locations</li>";
                msg += "<li>Add or remove locations</li>";
                msg += "<li>Make address corrections</li>";
                msg += "<li>Monitor shipping activity</li>";
                msg += "<li>Download PDF versions of posters</li>";
                msg += "<li>Access free HR forms and labor law resources</li>";
            msg += "</ul>";
            msg += "Thank you again for choosing the OutSolve LaborLawCenter’s Compliance Protection Plan™. With over 20 years in business and zero posting violations, you can feel confident in your choice.  <br /> <br />";
            msg += "Note: If your account has just been established with us, please don’t be alarmed if you don’t find any shipping history. Shipping history will be populated shortly after we ship your items. An email will also be sent to notify you of the shipping progress.<br /> <br />";
            msg += "If you have questions or need website assistance, please contact us at 800-745-9970 or <a mailto='complianceservice@laborlawcenter.com'>complianceservice@laborlawcenter.com</a><br /><br /> <img align='left' alt='OutSolve LaborLawCenter' height='49' src='https://www.complianceprotectionplan.com/images/LLC_logo.jpg' width='256' /></br></br></br><span style='color:#000000;font-family:Arial;font-size:12px;'>PO Box 103258<br />Pasadena, CA 91189-3258<br/>Phone: 800.745.9970 - Fax: 714.276.6445</span><br/><a href='https://www.laborlawcenter.com'>www.laborlawcenter.com</a><br/></div>";


            return msg;
        }
    }
}
