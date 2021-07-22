$(document).ready(function () {
	
	try { 		
		LogoImageFixOnSafari(); 
	}
	catch (er) {

	}	
});

function LogoImageFixOnSafari() 
{	
	 //if Safari Check
	 var isSafari = /constructor/i.test(window.HTMLElement) || (function (p) { return p.toString() === "[object SafariRemoteNotification]"; })(!window['safari'] || (typeof safari !== 'undefined' && window['safari'].pushNotification));
	 if(isSafari)
     {  
		//If the style attribute changes on the template image, create a clone with a new Id and style and append it to the parent
		var centerLogoTemplateImage = document.getElementById('center_logo_template_image');
		
		var observer = new MutationObserver(function(mutations) {		
			
			//When the Style changes:
			var $parent = $("#center_logo_image_wrapper");
            $("#center_logo_image").remove();
			
			var myclone = $("#center_logo_template_image").clone();
		    myclone.attr('style',"width:70px!important height:70px!important");
		    myclone.attr('id',"center_logo_image");		
			
			myclone.appendTo($parent);
		});

		observer.observe(centerLogoTemplateImage, { 
			  attributes: true, 
			  attributeFilter: ['style'] });
	 }
}