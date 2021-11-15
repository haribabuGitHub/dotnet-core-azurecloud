import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ClaimtypevsacordformComponent } from './claimtypevsacordform.component';

describe('ClaimtypevsacordformComponent', () => {
  let component: ClaimtypevsacordformComponent;
  let fixture: ComponentFixture<ClaimtypevsacordformComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ ClaimtypevsacordformComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(ClaimtypevsacordformComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
