import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { PolicysectionComponent } from './policysection.component';

describe('PolicysectionComponent', () => {
  let component: PolicysectionComponent;
  let fixture: ComponentFixture<PolicysectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ PolicysectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(PolicysectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
