import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { LobparametersetupComponent } from './lobparametersetup.component';

describe('LobparametersetupComponent', () => {
  let component: LobparametersetupComponent;
  let fixture: ComponentFixture<LobparametersetupComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ LobparametersetupComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(LobparametersetupComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
