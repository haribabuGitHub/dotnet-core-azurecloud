import { Component, OnInit } from '@angular/core';
import { IRoute, IworkScreen, RouteNavigationService } from '../../services/route-navigation.service';
import { Subscription } from 'rxjs';
import { Router, NavigationStart, NavigationEnd, Event, NavigationError } from '@angular/router';


@Component({
  selector: 'app-navigation-bar',
  templateUrl: './navigation-bar.component.html',
  styleUrls: ['./navigation-bar.component.scss']
})
export class NavigationBarComponent implements OnInit {
  subscription: Subscription;
  dataPassed: any;
  currentRoute = Array<IRoute>();
  workScreens = Array<IworkScreen>();

  constructor(private router: Router, private routeNavigationService: RouteNavigationService) { }

  ngOnInit() {
    this.router.events.subscribe((event: Event) => {
      if (event instanceof NavigationStart) {
        // Show loading indicator
      }

      if (event instanceof NavigationEnd) {
        // Hide loading indicator
        const url = event.url.split('/');
        this.currentRoute = [];
        let screenIdentifier = '';
        let title = '';
        for (let i = 0; i < url.length; i++) {
          const name = url[i];
          if (name !== '') {
            let href = (i === 0) ? '..' : '';

            href = href + '/' + name;
            const routeO: IRoute = {
              url: href,
              title: this.dataPassed.title[name] ? this.dataPassed.title[name] : name
            };
            screenIdentifier = name;
            title = this.dataPassed.title[name] ? this.dataPassed.title[name] : name;
            this.currentRoute.push(routeO);
          }
        }

        let isExist = false;
        for (let i = 0; i < this.workScreens.length; i++) {
          if (this.workScreens[i].name.toLowerCase() === screenIdentifier.toLowerCase()) {
            isExist = true;
            break;
          }
        }

        if (!isExist) {
          const workScreen: IworkScreen = {
            name: screenIdentifier,
            title: title,
            href: '../' + event.url,
            route: this.currentRoute
          };
          this.workScreens.push(workScreen);
          this.routeNavigationService.setWorkScreen(workScreen);
        }


      }

      if (event instanceof NavigationError) {
        // Hide loading indicator

        // Present error to user
        console.log(event.error);
      }
    });
    this.subscription = this.routeNavigationService.getRouteData().subscribe(x => {
      debugger;
      this.dataPassed = x;
    });
  }

}
