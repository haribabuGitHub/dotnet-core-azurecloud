import { Component, OnInit } from '@angular/core';
import { RouteNavigationService, IworkScreen } from '../../services/route-navigation.service';

@Component({
  selector: 'app-sidenav',
  templateUrl: './sidenav.component.html',
  styleUrls: ['./sidenav.component.scss']
})
export class SidenavComponent implements OnInit {
  workScreen: Array<IworkScreen>;
  isFormDirty = false;
  currentselection: any;
  constructor(private routeNavigationService: RouteNavigationService) {
    this.workScreen = Array<IworkScreen>();
  }

  ngOnInit() {
    this.routeNavigationService.getFormCtrl().subscribe((x) => { this.isFormDirty = x.dirty; });
    this.routeNavigationService.getWorkScreen().subscribe(x => {
      debugger;
      if (typeof (x) === 'number') {
        this.currentselection = null;
        this.workScreen.splice(x, 1);
      } else {
        let isFound = false;
        for (let i = 0; i < this.workScreen.length; i++) {
          if (this.workScreen[i].name === x.name) {
            isFound = true;
            break;
          }
        }
        if (!isFound) {
          this.workScreen.push(x);
        }
        this.currentselection = x;
      }
      this.isFormDirty = false;
    });
  }

  selected(workScreen) {
    this.currentselection = workScreen;
  }

}
