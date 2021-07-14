import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { Global360Component } from './global360.component';

describe('Global360Component', () => {
  let component: Global360Component;
  let fixture: ComponentFixture<Global360Component>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ Global360Component ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(Global360Component);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
