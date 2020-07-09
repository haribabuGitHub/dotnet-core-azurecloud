import { Component, OnInit } from '@angular/core';
import { RouteNavigationService, IworkScreen } from '../../services/route-navigation.service';

@Component({
  selector: 'app-sidenav',
  templateUrl: './sidenav.component.html',
  styleUrls: ['./sidenav.component.scss']
})
export class SidenavComponent implements OnInit {
  workScreen: Array<IworkScreen>;
  constructor(private routeNavigationService: RouteNavigationService) {
    this.workScreen = Array<IworkScreen>();
  }

  ngOnInit() {
    this.routeNavigationService.getWorkScreen().subscribe(x => {
      this.workScreen.push(x);
    });
  }

}
