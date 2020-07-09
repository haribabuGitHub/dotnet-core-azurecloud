import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { RouteNavigationService } from '../core/services/route-navigation.service';

const TitleResource = {
  utilities: 'Configuration Management',
  systemparameter: 'General System Parameter',
};

@Component({
  selector: 'app-utilities',
  templateUrl: './utilities.component.html',
  styleUrls: ['./utilities.component.scss']
})
export class UtilitiesComponent implements OnInit {
  txtSearch = '';
  titleResource = TitleResource;

  constructor(route: ActivatedRoute, private routeNavigationService: RouteNavigationService) {
    route.url.subscribe(() => {
      debugger;
      console.log(route.snapshot.firstChild.data);
      const data = route.snapshot.firstChild.data;
      data.title = this.titleResource;
      this.routeNavigationService.sendRouteData(data);
    });
  }

  ngOnInit() {
  }

}
