import { LocalStorageService } from 'angular-2-local-storage';
import { map } from 'rxjs/operators';
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { ConfigurationsetupService, RequiredFormat } from 'dxc-claims-lib';
import { forkJoin } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AppInitializer {
  rmaConfig: any = {};
  constructor(private http: HttpClient,
    private configService: ConfigurationsetupService,
    private localStorage: LocalStorageService) {

  }
  loadConfig() {
    const val = this.localStorage.get('clientId');
    if (val === null) {
      this.localStorage.set('clientId', '0');
    }
    let myPromiseArray = [];
    myPromiseArray.push(this.http
      .get('../rmacommon/config.json')
      .toPromise());
    myPromiseArray.push(this.http
      .get('./assets/config/buttonmap.json')
      .toPromise());

    return Promise.all(myPromiseArray).then(result => {
      const hostAddr = (window.location.protocol + '//' +
        window.location.hostname).toUpperCase();
      this.configService.config({
        SERVER: {
          RMUISERVER: result[0].RMUISERVER + '/RiskmasterUI',
          RMASERVER: result[0].RMASERVER + '/riskmasterapi',
          CLAIMSROOTURI: (result[0].CLAIMSROOTURI + (result[0].CLAIMSROOTURIVIRDIR != '' ? '/' + result[0].CLAIMSROOTURIVIRDIR : '')),
          UXRMASERVER: (window.location.protocol + '//' +
            window.location.hostname + (window.location.port ? ':' +
              window.location.port : '')),
          AUTHSERVER: result[0].AUTHSERVER,
          UTITILTYSERVER: result[0].UTITILTYSERVER,
          RESOURCESERVER: result[0].RESOURCESERVER,
          ENTITYSERVER: result[0].ENTITYSERVER,
          USERSERVER: result[0].USERSERVER,
          CODESERVER: result[0].CODESERVER
        },
        TIMEOUT: result[0].TIMEOUT,
        AUTHENTICATIONKEY: '',
        HELPLINK: result[0].RMAHELPLINK,
        REQUIRED: RequiredFormat.STAR,
        ButtonIcon: result[1],
        Settings: {},
        Resource: {}
      });
      if (result[0].hasOwnProperty('RMASERVERMAPPING') &&
        result[0].RMASERVERMAPPING.length > 0) {
        for (let key in result[0].RMASERVERMAPPING) {
          if (result[0].RMASERVERMAPPING[key].hasOwnProperty(hostAddr)) {
            this.configService.configservice.SERVER.RMASERVER = result[0].RMASERVERMAPPING[key][hostAddr];
            this.configService.configservice.SERVER.UXRMASERVER = hostAddr;
            break;
          }
        }
      }

      this.configService.configservice.SERVER.UXSERVERBASECONFIGPATH =
        this.configService.configservice.SERVER
          .UXRMASERVER + '/riskmasterux/assureclaims/#';

      this.configService.configservice.SERVER.UXSERVERUTILITYCONFIGPATH = this.configService.configservice.SERVER
        .UXRMASERVER + '/riskmasterux/assureclaimsutilities/#';

    }).catch((err: any) => {
      this.configService.config({
        SERVER: {
          CLAIMSERVER: 'http://localhost/claimsapi',
          CODESERVER: 'http://localhost/claimsapi',
          RESOURCESERVER: 'http://localhost/claimsapi',
          UTITILTYSERVER: 'http://localhost/claimsapi',
          ENTITYSERVER: 'http://localhost/claimsapi',
          RMASERVER: 'http://localhost/riskmasterapi'
        },
        TIMEOUT: '90',
        AUTHENTICATIONKEY: `a1WuztmA0oJKzv3N2JNvbWUBalcZ6/pIXWSNY+Ie7evkH
            ea089/pUH3xO6P6PXFH1pq3tituSAHYT6jlLCn8ELh59OxNmT8wwLeABoUq3dx9CVPEK3YcXUWGWZFM0cWtdUo9UuhpxrJzIQkOy2nJeKzjCqBFZKcFIjgR59rSTXs=`,
        HELPLINK: '',
        REQUIRED: RequiredFormat.BORDER,
        ButtonIcon: { "save": "save", "SAVE": "save" },
        Settings: {},
        Resource: {}
      });
      console.log('Error', err);
    });
    // return this.http
    //   .get('../rmacommon/config.json')
    //   .toPromise()
    //   .then((data: any) => {
    //     this.configService.config({
    //       SERVER: {
    //         RMASERVER: data.RMASERVER + '/' + data.RMASERVERVIRDIR,
    //         CLAIMSROOTURI: data.RMASERVER + '/' + data.CLAIMSROOTURIVIRDIR
    //       },
    //       TIMEOUT: '90',
    //       AUTHENTICATIONKEY: '',
    //       HELPLINK: '',
    //       REQUIRED: RequiredFormat.STAR
    //     });
    //   })
    //   .catch((err: any) => {
    //     this.configService.config({
    //       SERVER: {
    //         CLAIMSERVER: 'http://localhost/claimsapi',
    //         CODESERVER: 'http://localhost/claimsapi',
    //         RESOURCESERVER: 'http://localhost/claimsapi',
    //         UTITILTYSERVER: 'http://localhost/claimsapi',
    //         ENTITYSERVER: 'http://localhost/claimsapi',
    //         RMASERVER: 'http://localhost'
    //       },
    //       TIMEOUT: '90',
    //       AUTHENTICATIONKEY: `a1WuztmA0oJKzv3N2JNvbWUBalcZ6/pIXWSNY+Ie7evkH
    //       ea089/pUH3xO6P6PXFH1pq3tituSAHYT6jlLCn8ELh59OxNmT8wwLeABoUq3dx9CVPEK3YcXUWGWZFM0cWtdUo9UuhpxrJzIQkOy2nJeKzjCqBFZKcFIjgR59rSTXs=`,
    //       HELPLINK: '',
    //       REQUIRED: RequiredFormat.BORDER
    //     });
    //     console.log('Error', err);
    //   });


  }
}
