import { Component, OnInit } from '@angular/core';
import { RouteNavigationService, IworkScreen } from '../../services/route-navigation.service';

@Component({
  selector: 'app-sidenav',
  templateUrl: './sidenav.component.html',
  styleUrls: ['./sidenav.component.scss']
})
export class SidenavComponent implements OnInit {
  workScreen: Array<IworkScreen>;
  currentselection: any;
  constructor(private routeNavigationService: RouteNavigationService) {
    this.workScreen = Array<IworkScreen>();
  }

  ngOnInit() {
    this.routeNavigationService.getWorkScreen().subscribe(x => {
      if (typeof (x) === 'number') {
        this.workScreen.splice(x, 1);
      } else {
        this.workScreen.push(x);
      }
    });
  }

  selected(workScreen){
    this.currentselection = workScreen;
  }

}
