import { List } from 'immutable';
import { ResizeService,ConfigurationsetupService } from 'dxc-claims-lib';
import { Router } from '@angular/router';
import { RouteNavigationService, IRoute, ClaimsModule } from './../../services/route-navigation.service';
import { Component, OnInit, Output, EventEmitter } from '@angular/core';
import { ModuleNames } from 'ag-grid-community';
import { MenuConfigurationService } from './menu-configuration.service';
import { delay } from 'rxjs/operators';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-menu-configuration',
  templateUrl: './menu-configuration.component.html',
  styleUrls: ['./menu-configuration.component.scss']
})
export class MenuConfigurationComponent implements OnInit {
  moduleName = ClaimsModule;
  utMenuResources = List<[]>();
  utSystemParametersResources = List<[]>();
  utLobParametersResources = List<[]>();
  txtSearch = '';
  sizeIndicate;
  @Output() clickEvent = new EventEmitter<any>();
  globalResources: { [key: string]: string };
  constructor(private router: Router,
    private routeNavigationService: RouteNavigationService,
    private menuConfigService: MenuConfigurationService,
    private resizeSvc: ResizeService,
    private config:ConfigurationsetupService
  ) {
    this.resizeSvc.onResize$
      .pipe(delay(0))
      .subscribe(x => {
        this.sizeIndicate = x;
      });

  }

  ngOnInit() {
    this.menuConfigService.getUtilityMenu().subscribe((response) => {
      this.globalResources = this.config.configservice.Resource;
      this.utMenuResources = (response._embedded.menuList as List<any>);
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
}
