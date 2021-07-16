import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { SecuritysectionComponent } from './securitysection.component';

describe('SecuritysectionComponent', () => {
  let component: SecuritysectionComponent;
  let fixture: ComponentFixture<SecuritysectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ SecuritysectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(SecuritysectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
