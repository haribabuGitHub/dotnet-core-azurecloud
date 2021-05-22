import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router, NavigationStart, Event, NavigationEnd } from '@angular/router';
import { ThemeService } from 'src/app/themes/theme.service';
import { MatSlideToggleChange } from '@angular/material';
const TitleResource = {
  utilities: 'Configuration Manager',
  systemparameter: 'General System Parameter',
  lineofbusiness: 'Line Of business Parameter Setup',
  241: 'General Claim',
  847: 'Health Claim',
  846: 'Life Claim',
  844: 'Non- Occupational Claim',
  845: 'Property Claim',
  242: 'Vehicle Accident Claim',
  243: 'Worker\'s Compensation Claim',
  paymentparameter:'Payment Parameter'
};

@Component({
  selector: 'app-utilities',
  templateUrl: './utilities.component.html',
  styleUrls: ['./utilities.component.scss']
})
export class UtilitiesComponent implements OnInit {
  txtSearch = '';
  titleResource = TitleResource;

  constructor(private router: Router, route: ActivatedRoute, private themeService: ThemeService
    ) {
    route.url.subscribe(() => {
      if(route.snapshot.firstChild !== null){
        const data = route.snapshot.firstChild.data;
        data.title = this.titleResource;
      }

      // this.routeNavigationService.sendRouteData(data);
    });

    // this.router.events.subscribe((event: Event) => {
    //   debugger;
    //   if (event instanceof NavigationEnd) {
    //     // if (event && event.url.indexOf('/logout') >= 0) {
    //     // }
    //     var blankScreen = getBlankScreenFromPool();
    //     if (blankScreen != null) {
    //       var newscreenid = 'id1';
    //       blankScreen.setAttribute('id', 'system1');
    //       blankScreen.style.display = 'block';
    //       blankScreen.src = 'http://localhost/riskmasterux/assureclaims/#/utilities/systemparameter';
    //     }
    //   }
    // });
  }

  ngOnInit() {
  }
  updateFunc(e:MatSlideToggleChange) {
   
    if (e.checked==true)
    {
      this.themeService.setThemeName('dark');
     // localStorage.setItem('togglevalue',JSON.stringify(e.checked));
    }  
    else if(e.checked==false)
    {
     // localStorage.setItem('togglevalue',JSON.stringify(e.checked));
      this.themeService.setThemeName('light');
    }
  
  }

}

function getBlankScreenFromPool() {
  var blankScreen = null;
  var d = document.getElementById('scrollingFrame');
  if (d == null) return blankScreen;
  for (var i = 0; i < d.childNodes.length; i++) {
    var child = d.childNodes[i];
    if (child.nodeType === 1 && child['id'] == "blank") {
      blankScreen = child;
      break;
    }
  }
  if (blankScreen != null) {
    blankScreen.src = 'about:blank';
    //blankScreen.name = $rootScope.getTimeStamp();
  }
  return (blankScreen);
};
