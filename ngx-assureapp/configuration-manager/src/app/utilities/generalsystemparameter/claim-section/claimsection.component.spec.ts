import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ClaimsectionComponent } from './claimsection.component';

describe('ClaimsectionComponent', () => {
  let component: ClaimsectionComponent;
  let fixture: ComponentFixture<ClaimsectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ClaimsectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ClaimsectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
