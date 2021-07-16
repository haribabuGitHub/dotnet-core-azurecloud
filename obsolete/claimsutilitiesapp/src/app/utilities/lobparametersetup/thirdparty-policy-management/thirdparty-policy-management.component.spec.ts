import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ThirdpartyPolicyManagementComponent } from './thirdparty-policy-management.component';

describe('ThirdpartyPolicyManagementComponent', () => {
  let component: ThirdpartyPolicyManagementComponent;
  let fixture: ComponentFixture<ThirdpartyPolicyManagementComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ThirdpartyPolicyManagementComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ThirdpartyPolicyManagementComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
