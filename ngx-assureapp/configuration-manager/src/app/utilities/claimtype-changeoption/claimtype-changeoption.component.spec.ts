import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ClaimtypeChangeoptionComponent } from './claimtype-changeoption.component';

describe('ClaimtypeChangeoptionComponent', () => {
  let component: ClaimtypeChangeoptionComponent;
  let fixture: ComponentFixture<ClaimtypeChangeoptionComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ ClaimtypeChangeoptionComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(ClaimtypeChangeoptionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
