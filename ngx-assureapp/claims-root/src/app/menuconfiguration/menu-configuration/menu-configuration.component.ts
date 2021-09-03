import { DxcResizeService, ConfigurationsetupService } from '@dxc-technology/halstack-angular';
import { Router } from '@angular/router';
import { RouteNavigationService, IRoute, ClaimsModule } from './../../services/route-navigation.service';
import { Component, OnInit, Output, EventEmitter, ViewChild, ElementRef, HostListener, Input, AfterViewInit } from '@angular/core';
import { MenuConfigurationService } from './menu-configuration.service';
import { delay } from 'rxjs/operators';
import { MatSidenav } from '@angular/material/sidenav';

@Component({
  selector: 'app-menu-configuration',
  templateUrl: './menu-configuration.component.html',
  styleUrls: ['./menu-configuration.component.scss']
})
export class MenuConfigurationComponent implements OnInit, AfterViewInit {
  moduleName = ClaimsModule;
  utMenuResources = [];  
  txtSearch = '';
  sizeIndicate;
  zoneList: Array<any> = [
    //   {
    //   'title': 'Claims',
    //   'ref': 'claims',
    //   'menuUrl': 'utilities/menu',
    //   'active': false,
    //   'iconName': 'description'
    // }, {
    //   'title': 'Dashboard',
    //   'ref': 'dashboard',
    //   'menuUrl': 'utilities/menu',
    //   'active': false,
    //   'iconName': 'dashboard'
    // }, {
    //   'title': 'Maintenance',
    //   'ref': 'maintenance',
    //   'menuUrl': 'utilities/menu',
    //   'active': false,
    //   'iconName': 'build'
    // }, 
    {
      'title': 'Configuration Manager',
      'ref': 'configuration',
      'menuUrl': 'utilities/menu',
      'active': true,
      'iconName': 'perm_data_setting'
    }
    // , {
    //   'title': 'Security',
    //   'ref': 'security',
    //   'menuUrl': 'utilities/menu',
    //   'active': false,
    //   'iconName': 'security'
    // }
  ];
  @ViewChild('dialogstart', { read: ElementRef, static: false }) dialogstart: ElementRef;
  @ViewChild('returntoend', { read: ElementRef, static: false }) returntoend: ElementRef;
  @ViewChild('dialogend', { read: ElementRef, static: false }) dialogend: ElementRef;

  @Input() isMenuOpen: boolean = false;

  @Output() clickEvent = new EventEmitter<any>();
  @Output() menuOpenChange: EventEmitter<boolean> = new EventEmitter<boolean>();
  @ViewChild('sidenav', { static: false }) sidenav: MatSidenav;

  @HostListener('keydown.escape')
  escape() {
    this.closeMenu();
  }

  mode = 'side';

  constructor(private router: Router,
    private routeNavigationService: RouteNavigationService,
    private menuConfigService: MenuConfigurationService,
    private resizeSvc: DxcResizeService,
    public config: ConfigurationsetupService,
    private el: ElementRef
  ) {
    this.resizeSvc.onResize$
      .pipe(delay(0))
      .subscribe(x => {
        this.sizeIndicate = x;
        if (x > 2) {
          if (this.sidenav) {
            this.sidenav.open();
          }
          this.mode = 'side';
        } else {
          this.mode = 'over';
          if (this.sidenav) {
            this.sidenav.close();
          }
        }
      });

  }
  ngAfterViewInit(): void {
    setTimeout(() => {
      this.dialogstart.nativeElement.focus();
    }, 1);
  }

  ngOnInit() {
    let activeZone = this.zoneList.filter(zone => { return zone.active == true });
    this.menuConfigService.getUtilityMenu(activeZone[0]?.menuUrl).subscribe((response) => {
      this.utMenuResources = response._embedded.menuList;
    });
  }

  open = (title: string, moduleName: ClaimsModule, url: string) => {
    const route: IRoute = {
      screenId: '',
      title,
      moduleName,
      url
    };

    this.routeNavigationService.setscreenNavigate(route);
    this.clickEvent.emit(route);
  }

  openSideNav = () => {
    if (this.sidenav) {
      if (this.sidenav.opened) {
        this.sidenav.close();
      } else {

        this.sidenav.open();
      }
    }
  }

startKeyPress($event: any) {
  if ($event.shiftKey && $event.keyCode == 9 && $event.srcElement == this.dialogstart.nativeElement) {
    if (this.returntoend.nativeElement.focus) {
      this.returntoend.nativeElement.tabindex = "0";
      this.returntoend.nativeElement.focus();
    }
  }
}

closeMenu() {
  this.menuOpenChange.emit(!this.isMenuOpen);
}

changeMenu = (menu) => {
  this.zoneList.forEach(zone => { menu.ref == zone.ref ? zone.active = true : zone.active = false });
  this.menuConfigService.getUtilityMenu(menu.menuUrl).subscribe((response) => {
    this.utMenuResources = response._embedded.menuList;
  });
}

endFocus($event: any) {
  if (this.dialogstart.nativeElement.focus)
    this.dialogstart.nativeElement.focus();
}

returnFocusOut($event: any) {
  this.returntoend.nativeElement.tabindex = "-1";
}
}
