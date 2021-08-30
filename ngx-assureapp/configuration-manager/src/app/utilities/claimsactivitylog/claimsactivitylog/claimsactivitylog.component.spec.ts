import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ClaimsactivitylogComponent } from './claimsactivitylog.component';

describe('ClaimsactivitylogComponent', () => {
  let component: ClaimsactivitylogComponent;
  let fixture: ComponentFixture<ClaimsactivitylogComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ ClaimsactivitylogComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(ClaimsactivitylogComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
